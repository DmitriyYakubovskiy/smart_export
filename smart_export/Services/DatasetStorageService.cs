using Microsoft.Extensions.Hosting;

namespace smart_export.Services;

public class DatasetStorageService
{
    private readonly string _rootPath;

    public DatasetStorageService(IHostEnvironment hostEnvironment)
    {
        _rootPath = Path.Combine(hostEnvironment.ContentRootPath, "App_Data", "datasets");
    }

    public async Task<(string RelativePath, long SizeBytes)> SaveSourceCsvAsync(
        long datasetId,
        byte[] content,
        CancellationToken cancellationToken)
    {
        var directory = Path.Combine(_rootPath, datasetId.ToString(), "source");
        Directory.CreateDirectory(directory);

        var fileName = $"dataset_{datasetId}.csv";
        var fullPath = Path.Combine(directory, fileName);
        await File.WriteAllBytesAsync(fullPath, content, cancellationToken);

        return (GetRelativePath(fullPath), content.LongLength);
    }

    public async Task<(string RelativePath, string FileName, long SizeBytes)> SaveExportAsync(
        long datasetId,
        long exportJobId,
        string extension,
        byte[] content,
        CancellationToken cancellationToken)
    {
        var directory = Path.Combine(_rootPath, datasetId.ToString(), "exports");
        Directory.CreateDirectory(directory);

        var fileName = $"dataset_{datasetId}_export_{exportJobId}.{extension}";
        var fullPath = Path.Combine(directory, fileName);
        await File.WriteAllBytesAsync(fullPath, content, cancellationToken);

        return (GetRelativePath(fullPath), fileName, content.LongLength);
    }

    public Task<byte[]> ReadAsync(string relativePath, CancellationToken cancellationToken)
    {
        return File.ReadAllBytesAsync(GetFullPath(relativePath), cancellationToken);
    }

    public bool Exists(string? relativePath)
    {
        return !string.IsNullOrWhiteSpace(relativePath) && File.Exists(GetFullPath(relativePath));
    }

    public string GetFullPath(string relativePath)
    {
        return Path.Combine(_rootPath, relativePath);
    }

    private string GetRelativePath(string fullPath)
    {
        var relativePath = Path.GetRelativePath(_rootPath, fullPath);
        return relativePath.Replace('\\', '/');
    }
}
