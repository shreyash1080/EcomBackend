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

        public string Category { get; set; }
        public string Description { get; set; }

        public int Rank { get; set; }
    }
}
