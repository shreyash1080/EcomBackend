using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.AdminDashboard
{
    public class DashboardWidgetModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string WidgetType { get; set; } // "Carousel", "Grid", "Banner"
        public string Categories { get; set; } // "Mobile,Laptop"
        public int Limit { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ActiveFrom { get; set; }
        public DateTime? ActiveTo { get; set; }
    }
}
