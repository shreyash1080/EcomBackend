using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.EcomAdmin
{
    public class EcomAdminPromotionalContent
    {
        public  int  Id { get; set; }
        public byte[] ImageData { get; set; }
        public string MimeType { get; set; }
        public string PromotionalType { get; set; }
        public string Category { get; set; }
        public string DisplayLocation { get; set; }
    }
}
