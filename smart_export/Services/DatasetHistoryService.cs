using System.Text.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;
using smart_export.DataAccess.Contexts;
using smart_export.Entities;
using smart_export.Models.Requests;
using smart_export.Models.Responses;

namespace smart_export.Services;

public class DatasetHistoryService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly AppDbContext _context;
    private readonly DatasetStorageService _datasetStorageService;

    public DatasetHistoryService(
        AppDbContext context,
        DatasetStorageService datasetStorageService)
    {
        _context = context;
        _datasetStorageService = datasetStorageService;
    }

    public async Task<DatasetHistoryItemResponse> CreateAsync(CreateDatasetRequest request, string userId)
    {
        var fieldKeys = request.Fields
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (fieldKeys.Count == 0)
        {
            throw new InvalidOperationException("Выберите хотя бы одну колонку для датасета.");
        }

        var definitions = await _context.DatasetColumnDefinitions
            .Where(x => fieldKeys.Contains(x.FieldKey))
            .ToListAsync();

        var definitionsByKey = definitions.ToDictionary(
            x => x.FieldKey,
            x => x,
            StringComparer.OrdinalIgnoreCase);

        var missingKeys = fieldKeys
            .Where(x => !definitionsByKey.ContainsKey(x))
            .ToList();

        if (missingKeys.Count > 0)
        {
            throw new InvalidOperationException(
                $"Неизвестные поля датасета: {string.Join(", ", missingKeys)}.");
        }

        var dataset = new Dataset
        {
            Name = BuildDatasetName(request.Name),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = userId,
            ItemCount = 0,
            FilterSnapshotJson = JsonSerializer.Serialize(CloneRequest(request, fieldKeys), JsonOptions),
            GenerationStatus = DatasetJobStatus.Pending,
            GenerationProgress = 0,
            GenerationMessage = "Датасет поставлен в очередь на генерацию.",
        };

        dataset.Columns = fieldKeys
            .Select((fieldKey, index) => new DatasetColumn
            {
                ColumnDefinitionId = definitionsByKey[fieldKey].Id,
                SortOrder = index,
            })
            .ToList();

        _context.Datasets.Add(dataset);
        await _context.SaveChangesAsync();

        var createdByEmail = await _context.Users
            .Where(x => x.Id == userId)
            .Select(x => x.Email)
            .FirstOrDefaultAsync();

        return new DatasetHistoryItemResponse
        {
            Id = dataset.Id,
            Name = dataset.Name,
            CreatedAtUtc = dataset.CreatedAtUtc,
            CreatedByEmail = createdByEmail,
            ItemCount = dataset.ItemCount,
            FieldCount = dataset.Columns.Count,
            GenerationStatus = dataset.GenerationStatus.ToString(),
            GenerationProgress = dataset.GenerationProgress,
            GenerationMessage = dataset.GenerationMessage,
            SourceCsvAvailable = false,
        };
    }

    public async Task<List<DatasetHistoryItemResponse>> GetHistoryAsync(string userId, bool canAccessAllDatasets)
    {
        var query = _context.Datasets
            .AsNoTracking()
            .AsQueryable();

        if (!canAccessAllDatasets)
        {
            query = query.Where(x => x.CreatedByUserId == userId);
        }

        return await query
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new DatasetHistoryItemResponse
            {
                Id = x.Id,
                Name = x.Name,
                CreatedAtUtc = x.CreatedAtUtc,
                CreatedByEmail = x.CreatedByUser != null ? x.CreatedByUser.Email : null,
                ItemCount = x.ItemCount,
                FieldCount = x.Columns.Count,
                GenerationStatus = x.GenerationStatus.ToString(),
                GenerationProgress = x.GenerationProgress,
                GenerationMessage = x.GenerationMessage,
                SourceCsvAvailable = !string.IsNullOrWhiteSpace(x.SourceCsvPath),
            })
            .ToListAsync();
    }

    public async Task<DatasetDetailsResponse?> GetDetailsAsync(
        long datasetId,
        string userId,
        bool canAccessAllDatasets)
    {
        var dataset = await _context.Datasets
            .AsNoTracking()
            .Include(x => x.CreatedByUser)
            .Include(x => x.Columns)
                .ThenInclude(x => x.ColumnDefinition)
            .Include(x => x.Anamneses)
            .Include(x => x.ExportJobs)
            .FirstOrDefaultAsync(x => x.Id == datasetId);

        if (dataset == null)
        {
            return null;
        }

        EnsureAccess(dataset, userId, canAccessAllDatasets);

        return new DatasetDetailsResponse
        {
            Id = dataset.Id,
            Name = dataset.Name,
            CreatedAtUtc = dataset.CreatedAtUtc,
            CreatedByEmail = dataset.CreatedByUser?.Email,
            ItemCount = dataset.ItemCount,
            GenerationStatus = dataset.GenerationStatus.ToString(),
            GenerationProgress = dataset.GenerationProgress,
            GenerationMessage = dataset.GenerationMessage,
            GenerationStartedAtUtc = dataset.GenerationStartedAtUtc,
            GenerationCompletedAtUtc = dataset.GenerationCompletedAtUtc,
            SourceCsvAvailable = _datasetStorageService.Exists(dataset.SourceCsvPath),
            SourceCsvSizeBytes = dataset.SourceCsvSizeBytes,
            Columns = dataset.Columns
                .OrderBy(x => x.SortOrder)
                .Select(x => new DatasetColumnResponse
                {
                    Id = (int)x.Id,
                    FieldKey = x.ColumnDefinition?.FieldKey ?? string.Empty,
                    FieldLabel = x.ColumnDefinition?.FieldLabel ?? x.ColumnDefinitionId.ToString(),
                    SortOrder = x.SortOrder,
                })
                .ToList(),
            AppliedFilters = BuildAppliedFilters(dataset.FilterSnapshotJson),
            AnamnesisIds = dataset.Anamneses
                .OrderBy(x => x.SortOrder)
                .Select(x => x.StructuredAnamnesisId)
                .ToList(),
            ExportJobs = dataset.ExportJobs
                .OrderByDescending(x => x.RequestedAtUtc)
                .Select(MapExportJob)
                .ToList(),
        };
    }

    public async Task<DatasetExportJobResponse> EnqueueExportAsync(
        long datasetId,
        string format,
        string userId,
        bool canAccessAllDatasets)
    {
        var dataset = await _context.Datasets
            .Include(x => x.ExportJobs)
            .FirstOrDefaultAsync(x => x.Id == datasetId);

        if (dataset == null)
        {
            throw new KeyNotFoundException("Датасет не найден.");
        }

        EnsureAccess(dataset, userId, canAccessAllDatasets);

        if (dataset.GenerationStatus != DatasetJobStatus.Completed || !_datasetStorageService.Exists(dataset.SourceCsvPath))
        {
            throw new InvalidOperationException("Сначала дождитесь завершения генерации датасета.");
        }

        var exportFormat = ParseFormat(format);

        var activeJob = dataset.ExportJobs
            .Where(x =>
                x.Format == exportFormat &&
                (x.Status == DatasetJobStatus.Pending || x.Status == DatasetJobStatus.InProgress))
            .OrderByDescending(x => x.RequestedAtUtc)
            .FirstOrDefault();

        if (activeJob != null)
        {
            return MapExportJob(activeJob);
        }

        var exportJob = new DatasetExportJob
        {
            DatasetId = dataset.Id,
            Format = exportFormat,
            Status = DatasetJobStatus.Pending,
            Progress = 0,
            Message = "Экспорт поставлен в очередь.",
            RequestedByUserId = userId,
            RequestedAtUtc = DateTime.UtcNow,
        };

        _context.DatasetExportJobs.Add(exportJob);
        await _context.SaveChangesAsync();

        return MapExportJob(exportJob);
    }

    public async Task<(byte[] Content, string ContentType, string FileName)?> GetExportFileAsync(
        long datasetId,
        long exportJobId,
        string userId,
        bool canAccessAllDatasets,
        CancellationToken cancellationToken)
    {
        var exportJob = await _context.DatasetExportJobs
            .AsNoTracking()
            .Include(x => x.Dataset)
            .FirstOrDefaultAsync(
                x => x.Id == exportJobId && x.DatasetId == datasetId,
                cancellationToken);

        if (exportJob?.Dataset == null)
        {
            return null;
        }

        EnsureAccess(exportJob.Dataset, userId, canAccessAllDatasets);

        if (exportJob.Status != DatasetJobStatus.Completed ||
            string.IsNullOrWhiteSpace(exportJob.FilePath) ||
            !_datasetStorageService.Exists(exportJob.FilePath))
        {
            return null;
        }

        var content = await _datasetStorageService.ReadAsync(exportJob.FilePath, cancellationToken);
        var fileName = exportJob.FileName ?? BuildFallbackFileName(datasetId, exportJob.Format);

        return (content, GetContentType(exportJob.Format), fileName);
    }

    public async Task<DatasetPreviewResponse?> GetPreviewAsync(
        long datasetId,
        string userId,
        bool canAccessAllDatasets,
        int take,
        CancellationToken cancellationToken)
    {
        var dataset = await _context.Datasets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == datasetId, cancellationToken);

        if (dataset == null)
        {
            return null;
        }

        EnsureAccess(dataset, userId, canAccessAllDatasets);

        if (dataset.GenerationStatus != DatasetJobStatus.Completed ||
            string.IsNullOrWhiteSpace(dataset.SourceCsvPath) ||
            !_datasetStorageService.Exists(dataset.SourceCsvPath))
        {
            throw new InvalidOperationException("Предпросмотр доступен после завершения генерации датасета.");
        }

        var csvBytes = await _datasetStorageService.ReadAsync(dataset.SourceCsvPath, cancellationToken);
        var preview = ParseCsvPreview(csvBytes, take);
        return preview;
    }

    private static void EnsureAccess(Dataset dataset, string userId, bool canAccessAllDatasets)
    {
        if (!canAccessAllDatasets && !string.Equals(dataset.CreatedByUserId, userId, StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException("У вас нет доступа к этому датасету.");
        }
    }

    private static DatasetExportJobResponse MapExportJob(DatasetExportJob exportJob)
    {
        return new DatasetExportJobResponse
        {
            Id = exportJob.Id,
            Format = exportJob.Format.ToString(),
            Status = exportJob.Status.ToString(),
            Progress = exportJob.Progress,
            Message = exportJob.Message,
            RequestedAtUtc = exportJob.RequestedAtUtc,
            StartedAtUtc = exportJob.StartedAtUtc,
            CompletedAtUtc = exportJob.CompletedAtUtc,
            FileName = exportJob.FileName,
            FileSizeBytes = exportJob.FileSizeBytes,
        };
    }

    private static DatasetPreviewResponse ParseCsvPreview(byte[] csvBytes, int take)
    {
        var text = Encoding.UTF8.GetString(csvBytes);

        if (text.Length > 0 && text[0] == '\uFEFF')
        {
            text = text[1..];
        }

        var lines = text
            .Split(["\r\n", "\n"], StringSplitOptions.None)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();

        if (lines.Count == 0)
        {
            return new DatasetPreviewResponse();
        }

        var headers = lines[0].Split(';').ToList();
        var rows = lines
            .Skip(1)
            .Take(Math.Clamp(take, 1, 100))
            .Select(line => line.Split(';').ToList())
            .ToList();

        return new DatasetPreviewResponse
        {
            Headers = headers,
            Rows = rows,
            PreviewRowCount = rows.Count,
        };
    }

    private static List<DatasetAppliedFilterResponse> BuildAppliedFilters(string filterSnapshotJson)
    {
        if (string.IsNullOrWhiteSpace(filterSnapshotJson))
        {
            return [];
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<CreateDatasetRequest>(filterSnapshotJson, JsonOptions);

            if (snapshot == null)
            {
                return [];
            }

            var filters = new List<DatasetAppliedFilterResponse>();

            AddFilter(filters, "Disease", "Заболевание", snapshot.Disease);
            AddFilter(filters, "StElevationType", "Тип подъема ST", snapshot.StElevationType);
            AddFilter(filters, "QWaveType", "Зубец Q", snapshot.QWaveType);
            AddFilter(filters, "MyocardialInfarctionType", "Тип инфаркта миокарда", snapshot.MyocardialInfarctionType);
            AddFilter(filters, "Localization", "Локализация", snapshot.Localization);
            AddFilter(filters, "SeverityClass", "Класс тяжести", snapshot.SeverityClass);
            AddFilter(filters, "CagPerformed", "КАГ выполнена", FormatBool(snapshot.CagPerformed));
            AddFilter(filters, "CagResult", "Результат КАГ", snapshot.CagResult);
            AddRangeFilter(filters, "CagDate", "Дата КАГ", snapshot.CagDateFrom, snapshot.CagDateTo);
            AddFilter(filters, "MaxBp", "Максимальное повышение уровня АД", snapshot.MaxBp);
            AddRangeFilter(filters, "Creatinine", "Креатинин", snapshot.CreatinineFrom, snapshot.CreatinineTo);
            AddRangeFilter(filters, "Glucose", "Глюкоза", snapshot.GlucoseFrom, snapshot.GlucoseTo);
            AddFilter(filters, "SearchText", "Свободный поиск", snapshot.SearchText);
            AddRangeFilter(filters, "AnamnesisDate", "Дата анамнеза", snapshot.DateFrom, snapshot.DateTo);

            if (!string.IsNullOrWhiteSpace(snapshot.CheckpointMode) &&
                !string.Equals(snapshot.CheckpointMode, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                AddFilter(filters, "CheckpointMode", "Режим контрольных точек", snapshot.CheckpointMode);
            }

            AddFilterIfValue(filters, "MinIntervalDays", "Минимальный интервал, дней", snapshot.MinIntervalDays);
            AddFilterIfValue(filters, "PeriodMonths", "Шаг периода, месяцев", snapshot.PeriodMonths);
            AddFilterIfValue(filters, "ToleranceDays", "Окно допуска, дней", snapshot.ToleranceDays);
            AddFilterIfValue(filters, "AllowedMissingPoints", "Допустимо пропусков", snapshot.AllowedMissingPoints);

            if (snapshot.OnlyInvalid)
            {
                AddFilter(filters, "OnlyInvalid", "Режим списка", "Только ошибочные");
            }

            if (snapshot.FieldFilters.Count > 0)
            {
                foreach (var fieldFilter in snapshot.FieldFilters)
                {
                    filters.Add(new DatasetAppliedFilterResponse
                    {
                        Key = $"FieldFilter:{fieldFilter.FieldKey}",
                        Label = $"Расширенный фильтр: {DatasetFieldCatalog.GetFieldTitle(fieldFilter.FieldKey)}",
                        Value = FormatAdvancedFilter(fieldFilter),
                    });
                }
            }

            return filters;
        }
        catch
        {
            return [];
        }
    }

    private static void AddFilter(
        List<DatasetAppliedFilterResponse> filters,
        string key,
        string label,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        filters.Add(new DatasetAppliedFilterResponse
        {
            Key = key,
            Label = label,
            Value = value.Trim(),
        });
    }

    private static void AddFilterIfValue(
        List<DatasetAppliedFilterResponse> filters,
        string key,
        string label,
        int? value)
    {
        if (!value.HasValue)
        {
            return;
        }

        filters.Add(new DatasetAppliedFilterResponse
        {
            Key = key,
            Label = label,
            Value = value.Value.ToString(),
        });
    }

    private static void AddRangeFilter(
        List<DatasetAppliedFilterResponse> filters,
        string key,
        string label,
        DateTime? from,
        DateTime? to)
    {
        if (!from.HasValue && !to.HasValue)
        {
            return;
        }

        var value = $"{FormatDateOnly(from)} - {FormatDateOnly(to)}";

        filters.Add(new DatasetAppliedFilterResponse
        {
            Key = key,
            Label = label,
            Value = value,
        });
    }

    private static void AddRangeFilter(
        List<DatasetAppliedFilterResponse> filters,
        string key,
        string label,
        decimal? from,
        decimal? to)
    {
        if (!from.HasValue && !to.HasValue)
        {
            return;
        }

        var value = $"{FormatDecimal(from)} - {FormatDecimal(to)}";

        filters.Add(new DatasetAppliedFilterResponse
        {
            Key = key,
            Label = label,
            Value = value,
        });
    }

    private static string FormatAdvancedFilter(FieldFilterRequest filter)
    {
        var operatorLabel = filter.Operator switch
        {
            "equals" => "равно",
            "notEquals" => "не равно",
            "greaterOrEqual" => "от",
            "lessOrEqual" => "до",
            "between" => "диапазон",
            "isEmpty" => "пусто",
            "isNotEmpty" => "не пусто",
            _ => "содержит",
        };

        if (filter.Operator == "between")
        {
            return $"{operatorLabel}: {filter.Value ?? "-"} .. {filter.ValueTo ?? "-"}";
        }

        if (filter.Operator is "isEmpty" or "isNotEmpty")
        {
            return operatorLabel;
        }

        return $"{operatorLabel}: {filter.Value ?? "-"}";
    }

    private static string FormatBool(bool? value)
    {
        return value switch
        {
            true => "Да",
            false => "Нет",
            null => string.Empty,
        };
    }

    private static string FormatDateOnly(DateTime? value)
    {
        return value.HasValue ? value.Value.ToString("dd.MM.yyyy") : "—";
    }

    private static string FormatDecimal(decimal? value)
    {
        return value.HasValue ? value.Value.ToString("0.##") : "—";
    }

    private static CreateDatasetRequest CloneRequest(CreateDatasetRequest request, List<string> fieldKeys)
    {
        return new CreateDatasetRequest
        {
            Name = request.Name?.Trim(),
            Fields = [.. fieldKeys],
            Disease = request.Disease,
            StElevationType = request.StElevationType,
            QWaveType = request.QWaveType,
            MyocardialInfarctionType = request.MyocardialInfarctionType,
            Localization = request.Localization,
            SeverityClass = request.SeverityClass,
            CagPerformed = request.CagPerformed,
            CagResult = request.CagResult,
            CagDateFrom = request.CagDateFrom,
            CagDateTo = request.CagDateTo,
            MaxBp = request.MaxBp,
            CreatinineFrom = request.CreatinineFrom,
            CreatinineTo = request.CreatinineTo,
            GlucoseFrom = request.GlucoseFrom,
            GlucoseTo = request.GlucoseTo,
            SearchText = request.SearchText,
            DateFrom = request.DateFrom,
            DateTo = request.DateTo,
            CheckpointMode = request.CheckpointMode,
            MinIntervalDays = request.MinIntervalDays,
            PeriodMonths = request.PeriodMonths,
            ToleranceDays = request.ToleranceDays,
            AllowedMissingPoints = request.AllowedMissingPoints,
            OnlyInvalid = request.OnlyInvalid,
            Page = 1,
            PageSize = request.PageSize,
            FieldFilters = request.FieldFilters
                .Select(x => new FieldFilterRequest
                {
                    FieldKey = x.FieldKey,
                    Operator = x.Operator,
                    Value = x.Value,
                    ValueTo = x.ValueTo,
                })
                .ToList(),
        };
    }

    private static DatasetExportFormat ParseFormat(string? format)
    {
        return format?.Trim().ToLowerInvariant() switch
        {
            "csv" => DatasetExportFormat.Csv,
            "excel" => DatasetExportFormat.Excel,
            "spss" => DatasetExportFormat.Spss,
            _ => throw new InvalidOperationException("Поддерживаются форматы CSV, Excel и SPSS CSV."),
        };
    }

    private static string BuildDatasetName(string? name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            return name.Trim();
        }

        return $"Датасет от {DateTime.Now:dd.MM.yyyy HH:mm}";
    }

    private static string GetContentType(DatasetExportFormat format)
    {
        return format switch
        {
            DatasetExportFormat.Excel => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "text/csv; charset=utf-8",
        };
    }

    private static string BuildFallbackFileName(long datasetId, DatasetExportFormat format)
    {
        return format switch
        {
            DatasetExportFormat.Excel => $"dataset_{datasetId}.xlsx",
            DatasetExportFormat.Spss => $"dataset_{datasetId}_spss.csv",
            _ => $"dataset_{datasetId}.csv",
        };
    }
}
