using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Ecommerce
{
    public class OrderItemWithProduct
    {
        public long OrderItemId { get; set; }
        public long OrderId { get; set; }
        public int ProductId { get; set; }
        public int? VariantId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }

        // Product fields
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Supplier { get; set; }

        // Image (from OUTER APPLY)
        public byte[] ImageData { get; set; }
        public string MimeType { get; set; }

        // Convert to Base64 for frontend
        public string ImageBase64 =>
            ImageData != null ? $"data:{MimeType};base64,{Convert.ToBase64String(ImageData)}" : null;
    }
}
