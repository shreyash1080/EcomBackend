using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.Ecommerce
{
    public class ProductStatistics
    {
        public int Id { get; set; }
        public long ProductId { get; set; }
        public bool IsPromoted { get; set; }
        public long SalesCount { get; set; }
        public long ViewCount { get; set; }
        public int RatingAverage { get; set; }
        public int PopularityScore { get; set; }
        public DateTime LastUpdated { get; set; }

    }
}
