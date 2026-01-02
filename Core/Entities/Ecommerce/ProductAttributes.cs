using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Ecommerce
{
    public class ProductAttributes
    {
        public long? Id { get; set; }
        public long? ProductId { get; set; }
        public string? AttributeName { get; set; } = null!;
        public string? AttributeValue { get; set; } = null!;
    }
}
