using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce.Orders
{
    public class OrderItemResponse
    {
        public long OrderItemId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Product info
        public string ProductName { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Supplier { get; set; }

        // Image
        public string? ImageBase64 { get; set; }
        public string? MimeType { get; set; }
    }
}
