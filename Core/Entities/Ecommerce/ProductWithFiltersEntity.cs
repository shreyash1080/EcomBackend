using System.Collections.Generic;

namespace Core.Entities.Ecommerce
{
    public class ProductFilterInput
    {
        public string? SearchQuery { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? IsAvailable { get; set; }

        public List<AttributeFilterInput>? Attributes { get; set; }
    }

    public class AttributeFilterInput
    {
        public string Key { get; set; } = null!;      // e.g. "Brand"
        public List<string> Values { get; set; } = new(); // e.g. ["Nike", "Adidas"]
    }
}