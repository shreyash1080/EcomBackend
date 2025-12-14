using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Ecommerce
{
    public class SearchProduct
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Category { get; set; }

        public decimal Price { get; set; }
        public decimal? Discount { get; set; }

        public string? MimeType { get; set; }
        public byte[]? ImageData { get; set; }

        public int TotalRank { get; set; }
    }

}
