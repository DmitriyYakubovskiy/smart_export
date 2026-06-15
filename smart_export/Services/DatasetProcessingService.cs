using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using smart_export.DataAccess.Contexts;
using smart_export.Entities;
using smart_export.Models.Requests;

namespace smart_export.Services;

public class DatasetProcessingService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly AppDbContext _context;
    private readonly AnamnesisQueryService _anamnesisQueryService;
    private readonly ExportService _exportService;
    private readonly DatasetStorageService _datasetStorageService;
    private readonly ILogger<DatasetProcessingService> _logger;

    public DatasetProcessingService(
        AppDbContext context,
        AnamnesisQueryService anamnesisQueryService,
        ExportService exportService,
        DatasetStorageService datasetStorageService,
        ILogger<DatasetProcessingService> logger)
    {
        _context = context;
        _anamnesisQueryService = anamnesisQueryService;
        _exportService = exportService;
        _datasetStorageService = datasetStorageService;
        _logger = logger;
    }

    public async Task<bool> ProcessNextGenerationAsync(CancellationToken cancellationToken)
    {
        var dataset = await _context.Datasets
            .Include(x => x.Columns)
                .ThenInclude(x => x.ColumnDefinition)
            .Include(x => x.Anamneses)
            .Where(x => x.GenerationStatus == DatasetJobStatus.Pending)
            .OrderBy(x => x.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (dataset == null)
        {
            return false;
        }

        try
        {
            SetGenerationState(dataset, DatasetJobStatus.InProgress, 10, "Подготовка выборки.");
            dataset.GenerationStartedAtUtc = DateTime.UtcNow;
            dataset.GenerationCompletedAtUtc = null;
            await _context.SaveChangesAsync(cancellationToken);

            var snapshot = JsonSerializer.Deserialize<CreateDatasetRequest>(dataset.FilterSnapshotJson, JsonOptions);

            if (snapshot == null)
            {
                throw new InvalidOperationException("Не удалось прочитать параметры генерации датасета.");
            }

            var filter = BuildFilter(snapshot);
            var fields = dataset.Columns
                .OrderBy(x => x.SortOrder)
                .Select(x => x.ColumnDefinition?.FieldKey)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .ToList();

            if (fields.Count == 0)
            {
                throw new InvalidOperationException("Для датасета не выбраны колонки.");
            }

            SetGenerationState(dataset, DatasetJobStatus.InProgress, 30, "Получаем анамнезы по фильтрам.");
            await _context.SaveChangesAsync(cancellationToken);

            var rows = await _anamnesisQueryService.GetForExportAsync(filter);

            if (rows.Count == 0)
            {
                throw new InvalidOperationException("По выбранным фильтрам не найдено ни одного анамнеза.");
            }

            SetGenerationState(dataset, DatasetJobStatus.InProgress, 70, "Сохраняем состав датасета.");

            if (dataset.Anamneses.Count > 0)
            {
                _context.DatasetAnamneses.RemoveRange(dataset.Anamneses);
            }

            dataset.ItemCount = rows.Count;
            dataset.Anamneses = rows
                .Select((row, index) => new DatasetAnamnesis
                {
                    StructuredAnamnesisId = row.Id,
                    SortOrder = index,
                })
                .ToList();

            await _context.SaveChangesAsync(cancellationToken);

            SetGenerationState(dataset, DatasetJobStatus.InProgress, 90, "Сохраняем исходный CSV.");
            await _context.SaveChangesAsync(cancellationToken);

            var csvBytes = _exportService.ExportToCsv(rows, fields);
            var fileInfo = await _datasetStorageService.SaveSourceCsvAsync(dataset.Id, csvBytes, cancellationToken);

            dataset.SourceCsvPath = fileInfo.RelativePath;
            dataset.SourceCsvSizeBytes = fileInfo.SizeBytes;
            dataset.GenerationCompletedAtUtc = DateTime.UtcNow;
            SetGenerationState(dataset, DatasetJobStatus.Completed, 100, "Датасет готов к экспорту.");
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка генерации датасета {DatasetId}", dataset.Id);

            dataset.GenerationCompletedAtUtc = DateTime.UtcNow;
            SetGenerationState(dataset, DatasetJobStatus.Failed, dataset.GenerationProgress, ex.Message);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    public async Task<bool> ProcessNextExportAsync(CancellationToken cancellationToken)
    {
        var exportJob = await _context.DatasetExportJobs
            .Include(x => x.Dataset)
            .Where(x => x.Status == DatasetJobStatus.Pending)
            .OrderBy(x => x.RequestedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        if (exportJob == null)
        {
            return false;
        }

        try
        {
            exportJob.Status = DatasetJobStatus.InProgress;
            exportJob.Progress = 10;
            exportJob.Message = "Подготавливаем экспорт.";
            exportJob.StartedAtUtc = DateTime.UtcNow;
            exportJob.CompletedAtUtc = null;
            await _context.SaveChangesAsync(cancellationToken);

            if (exportJob.Dataset == null ||
                exportJob.Dataset.GenerationStatus != DatasetJobStatus.Completed ||
                !_datasetStorageService.Exists(exportJob.Dataset.SourceCsvPath))
            {
                throw new InvalidOperationException("Исходный CSV для датасета пока не готов.");
            }

            exportJob.Progress = 45;
            exportJob.Message = "Читаем сохраненный CSV.";
            await _context.SaveChangesAsync(cancellationToken);

            var sourceCsvBytes = await _datasetStorageService.ReadAsync(
                exportJob.Dataset.SourceCsvPath!,
                cancellationToken);

            exportJob.Progress = 80;
            exportJob.Message = "Формируем файл для скачивания.";
            await _context.SaveChangesAsync(cancellationToken);

            var (bytes, extension) = exportJob.Format switch
            {
                DatasetExportFormat.Excel => (_exportService.ExportCsvBytesToExcel(sourceCsvBytes), "xlsx"),
                DatasetExportFormat.Spss => (sourceCsvBytes, "csv"),
                _ => (sourceCsvBytes, "csv"),
            };

            var fileInfo = await _datasetStorageService.SaveExportAsync(
                exportJob.DatasetId,
                exportJob.Id,
                extension,
                bytes,
                cancellationToken);

            exportJob.FilePath = fileInfo.RelativePath;
            exportJob.FileName = fileInfo.FileName;
            exportJob.FileSizeBytes = fileInfo.SizeBytes;
            exportJob.CompletedAtUtc = DateTime.UtcNow;
            exportJob.Status = DatasetJobStatus.Completed;
            exportJob.Progress = 100;
            exportJob.Message = "Файл готов к скачиванию.";
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка экспорта датасета {DatasetId}, задача {ExportJobId}",
                exportJob.DatasetId,
                exportJob.Id);

            exportJob.CompletedAtUtc = DateTime.UtcNow;
            exportJob.Status = DatasetJobStatus.Failed;
            exportJob.Message = ex.Message;
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    private static AnamnesisFilterRequest BuildFilter(CreateDatasetRequest snapshot)
    {
        return new AnamnesisFilterRequest
        {
            Disease = snapshot.Disease,
            StElevationType = snapshot.StElevationType,
            QWaveType = snapshot.QWaveType,
            MyocardialInfarctionType = snapshot.MyocardialInfarctionType,
            Localization = snapshot.Localization,
            SeverityClass = snapshot.SeverityClass,
            CagPerformed = snapshot.CagPerformed,
            CagResult = snapshot.CagResult,
            CagDateFrom = snapshot.CagDateFrom,
            CagDateTo = snapshot.CagDateTo,
            MaxBp = snapshot.MaxBp,
            CreatinineFrom = snapshot.CreatinineFrom,
            CreatinineTo = snapshot.CreatinineTo,
            GlucoseFrom = snapshot.GlucoseFrom,
            GlucoseTo = snapshot.GlucoseTo,
            SearchText = snapshot.SearchText,
            DateFrom = snapshot.DateFrom,
            DateTo = snapshot.DateTo,
            CheckpointMode = snapshot.CheckpointMode,
            MinIntervalDays = snapshot.MinIntervalDays,
            PeriodMonths = snapshot.PeriodMonths,
            ToleranceDays = snapshot.ToleranceDays,
            AllowedMissingPoints = snapshot.AllowedMissingPoints,
            OnlyInvalid = snapshot.OnlyInvalid,
            FieldFilters = snapshot.FieldFilters,
            Page = 1,
            PageSize = int.MaxValue,
        };
    }

    private static void SetGenerationState(
        Dataset dataset,
        DatasetJobStatus status,
        int progress,
        string? message)
    {
        dataset.GenerationStatus = status;
        dataset.GenerationProgress = progress;
        dataset.GenerationMessage = message;
    }
}
