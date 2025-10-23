using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.EcomAdmin
{
    public class EcomAdminPromotionalContentModel
    {
        public int Id { get; set; }
        public string ImageData { get; set; }
        public string MimeType { get; set; }
        public string PromotionalType { get; set; }
        public string Category { get; set; }
        public string DisplayLocation { get; set; }
    }
}
