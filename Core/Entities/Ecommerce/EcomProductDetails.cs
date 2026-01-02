using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Ecommerce
{
    public class EcomProductDetails
    {
        public int ProductId { get; set; }
        List<EcomProductEntity> Products { get; set; } = new List<EcomProductEntity>();
        public virtual ICollection<ProductAttributes> ProductAttributes { get; set; } = new List<ProductAttributes>();
        public byte RatingValue { get; set; }
    }
}
