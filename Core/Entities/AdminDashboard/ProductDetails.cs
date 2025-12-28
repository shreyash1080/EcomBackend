using Core.Entities.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.AdminDashboard
{
    public class ProductDetails
    {
        public int ProductId { get; set; }
        List<Product> Products { get; set; } = new List<Product>();

        public virtual ICollection<ProductAttributes> ProductAttributes { get; set; } = new List<ProductAttributes>();

        public byte RatingValue { get; set; }

    }
}
