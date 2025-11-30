using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    public class SellerHub : Hub
    {
        public async Task JoinSellerGroup(string sellerId)
        {
            try
            {
                // Logic: Groups use strings internally.
                // Case matters! "seller-12" is different from "Seller-12"
                string groupName = $"seller-{sellerId}";

                await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

                Console.WriteLine($"✅ Seller {sellerId} joined group: {groupName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error joining group: {ex.Message}");
                throw; // Throw so React sees the error
            }
        }

        // 2. CHANGE int -> string here too
        public async Task NotifySeller(string sellerId, object orderData)
        {
            string groupName = $"seller-{sellerId}";
            await Clients.Group(groupName).SendAsync("NotifySeller", orderData);
        }
    }
}