using Common.Response;

namespace Core.Interfaces.ECommerce.InventoryService
{
    public interface IInventoryLockService
    {
        /// <summary>
        /// Tries to acquire a distributed lock for multiple items at once.
        /// </summary>
        /// <param name="items">Dictionary of ProductId -> Quantity</param>
        /// <returns>True if lock acquired and stock exists. False otherwise.</returns>
        Task<bool> TryReserveBulkStockAsync(Dictionary<string, int> items);

        /// <summary>
        /// Releases stock back to the system (e.g., after payment failure).
        /// </summary>
        Task ReleaseBulkStockAsync(Dictionary<string, int> items);

        /// <summary>
        /// Admin utility to seed initial stock.
        /// </summary>
        Task SetInitialStockAsync(int productId, int stock);
    }


}