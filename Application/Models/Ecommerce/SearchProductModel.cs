using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce
{
    public class SearchProductModel
    {
        
            public int Id { get; set; }
            public string Name { get; set; } = null!;

            public string Category { get; set; }
            public string Description { get; set; }

            public int Rank { get; set; }
        
    }
}
