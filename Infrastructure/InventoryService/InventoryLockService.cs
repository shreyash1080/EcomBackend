using Common.Response;
using Core.Interfaces.ECommerce.InventoryService; 
using Microsoft.Extensions.Logging;
using RedLockNet;
using StackExchange.Redis;
using IDatabase = StackExchange.Redis.IDatabase;
namespace Infrastructure.Service.InventoryLockService
{
    public class InventoryLockService : IInventoryLockService
    {
        private readonly IDistributedLockFactory _lockFactory;
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _redisDatabase;
        private readonly ILogger<InventoryLockService> _logger;

        public InventoryLockService(
            IDistributedLockFactory distributedLockFactory,
            IConnectionMultiplexer redis,
            ILogger<InventoryLockService> logger)
        {
            _lockFactory = distributedLockFactory;
            _redis = redis;
            _redisDatabase = redis.GetDatabase();   // ✔ FIX
            _logger = logger;
        }


        public async Task<bool> TryReserveBulkStockAsync(Dictionary<string, int> items)
        {
            var acquiredLocks = new List<IRedLock>();

            try
            {
                // 1. QUEUE UP: Lock every product ID involved in this order.
                // This forces other users wanting THESE products to wait a few milliseconds.
                foreach (var item in items)
                {
                    var lockKey = $"lock:product:{item.Key}";

                    //Redis: Checks if anyone has the iPhone key.
                    //Result: No one has it. You get the Lock.
                    //Status: You are holding the iPhone key. acquiredLocks list has 1 key.
                    var redLock = await _lockFactory.CreateLockAsync(lockKey,TimeSpan.FromSeconds(5),TimeSpan.FromSeconds(20),TimeSpan.FromMilliseconds(100));
                    //// Expiry (Safety), Wait (Max time to wait to acquire the lock), Retry (Time between retries)



                    if (redLock.IsAcquired)
                    {
                        acquiredLocks.Add(redLock);
                    }
                    else
                    {
                        _logger.LogWarning("Lock is Acquired.");
                        return false;
                    }
                }

                // 2. CHECK: Since we are alone in the room, we check the numbers.
                foreach (var item in items)
                {
                    var stockKey = $"product:{item.Key}:stock";
                    var currentStockValue = await _redisDatabase.StringGetAsync(stockKey);

                    // Handle null/empty redis key as 0 stock
                    int currentStock = (int?)currentStockValue ?? 0;

                    if (currentStock < item.Value)
                    {
                       
                        return false; // Not enough stock for this item
                    }
                }

                // 3. UPDATE: We write the new numbers.
                foreach (var item in items)
                {
                    var stockKey = $"product:{item.Key}:stock";
                    await _redisDatabase.StringDecrementAsync(stockKey, item.Value);
                }

                return true; // Successfully reserved stock
            }
            finally
            {
                // 4. LEAVE: Unlock everything so the next person in queue can enter.
                foreach (var lockObj in acquiredLocks)
                {
                    lockObj.Dispose();//// This sends the "UNLOCK" command to Redis
                }
            }
        }

        //This method is the "Restocking" logic. It is used to put items back on the shelf when a sale fails or expires. or Rollback logic
        public async Task ReleaseBulkStockAsync(Dictionary<string, int> items)
        {
            try
            {
                var batch = _redisDatabase.CreateBatch();//You open a new "Order Slip." You are telling the Redis library: "Don't send anything to the server yet. Just write it down on this slip.
                foreach (var item in items)
                {
                    var stockKey = $"product:{item.Key}:stock";
                    batch.StringIncrementAsync(stockKey, item.Value);//You write down on the slip: "Increase the stock of product X by Y."

                    batch.Execute();
                    await Task.CompletedTask;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing bulk stock.");
                throw;

            }
        }

        public async Task SetInitialStockAsync(int productId, int stock)
        {
            var key = $"product:{productId}:stock";
            // Just overwrite the value
            await _redisDatabase.StringSetAsync(key, stock);
        }

    }
}
