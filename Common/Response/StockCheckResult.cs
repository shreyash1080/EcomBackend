using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Response
{
    public class StockCheckResult
    {
        public bool IsSuccess { get; set; }
        public string FailedProductId { get; set; }
        public int AvailableStock { get; set; } = 0;
    }
}
