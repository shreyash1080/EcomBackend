using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce
{
    public class EcomHomeLayout
    {
        public string Title { get; set; } = string.Empty;

        public string[] Categories { get; set; } = Array.Empty<string>();

        public int Limit { get; set; }
    }
}
