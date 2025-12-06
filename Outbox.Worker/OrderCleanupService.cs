using Application.Services;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.ECommerce.InventoryService;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.Services.Background
{
    public class OrderCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OrderCleanupService> _logger;

        public OrderCleanupService(IServiceProvider serviceProvider, ILogger<OrderCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessExpiredOrdersAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in OrderCleanupService");
                }

                // Run every 1 minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }


        private async Task ProcessExpiredOrdersAsync()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<OrdersContext>();
                var inventoryLock = scope.ServiceProvider.GetRequiredService<IInventoryLockService>();

                var timeoutThreshold = DateTime.UtcNow.AddMinutes(-15);

                // Fetch limited batch to avoid locking table too long
                var expiredOrders = await dbContext.Orders
                    .Include(o => o.OrderItems)
                    .Where(o => o.OrderStatusId == 0 && o.OrderDate < timeoutThreshold)
                    .Take(50) // Safety limit
                    .ToListAsync();

                if (expiredOrders.Any())
                {
                    _logger.LogInformation($"Found {expiredOrders.Count} expired orders.");

                    foreach (var order in expiredOrders)
                    {
                        try
                        {
                            // RELOAD the order to ensure nobody else touched it in the last few milliseconds
                            // and ensure we lock this row if possible, or just check status.
                            var freshOrder = await dbContext.Orders
                                                          .Include(o => o.OrderItems)
                                                          .FirstOrDefaultAsync(o => o.OrderId == order.OrderId);

                            // SAFETY CHECK: Is it STILL pending? 
                            // If Consumer picked it up, status might be 2 (Processing) or 3 (Completed)
                            if (freshOrder == null || freshOrder.OrderStatusId != 1)
                            {
                                _logger.LogWarning($"Order {order.OrderId} status changed! Skipping cleanup.");
                                continue;
                            }

                            // 1. Mark as Cancelled FIRST (in SQL)
                            // We do this first so the Consumer can't process it anymore.
                            freshOrder.OrderStatusId = 4; // Cancelled

                            // Use a version/timestamp check here if you want to be extra safe
                            await dbContext.SaveChangesAsync();

                            // 2. NOW Release Redis Stock
                            // If this fails, it's okay. Losing a bit of Redis stock is better than overselling.
                            var itemsToRelease = freshOrder.OrderItems.ToDictionary(
                                x => x.ProductId.ToString(),
                                x => x.Quantity
                            );
                            await inventoryLock.ReleaseBulkStockAsync(itemsToRelease);

                            _logger.LogInformation($"Order {order.OrderId} cancelled and stock released.");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error cleaning up order");
                        }
                    }
                }
            }
        }
    }
}