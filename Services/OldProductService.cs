using Microsoft.Extensions.Hosting;

namespace WebApi.Services;

public class OldProductsCleanupService : BackgroundService
{
    private readonly IServiceProvider _provider;
    private readonly ILogger<OldProductsCleanupService> _logger;

    public OldProductsCleanupService(IServiceProvider provider, ILogger<OldProductsCleanupService> logger)
    {
        _provider = provider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _provider.CreateScope(); // создаём scope
            var productService = scope.ServiceProvider.GetRequiredService<ProductService>();

            var removed = await productService.RemoveOldProductsAsync();
            if (removed > 0)
                _logger.LogInformation("Removed {Count} old products", removed);

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}