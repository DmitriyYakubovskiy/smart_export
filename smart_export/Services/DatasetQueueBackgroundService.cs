using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace smart_export.Services;

public class DatasetQueueBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<DatasetQueueBackgroundService> _logger;

    public DatasetQueueBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<DatasetQueueBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<DatasetProcessingService>();

                var didWork = await processor.ProcessNextGenerationAsync(stoppingToken);

                if (!didWork)
                {
                    didWork = await processor.ProcessNextExportAsync(stoppingToken);
                }

                await Task.Delay(didWork ? 250 : 1500, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Фоновый обработчик датасетов завершился с ошибкой.");
                await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
