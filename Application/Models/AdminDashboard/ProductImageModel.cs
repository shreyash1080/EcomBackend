using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.AdminDashboard
{
    public class ProductImageModel
    {
        public int? Id { get; set; }         
        public byte[]? ImageData { get; set; } 
        public string? MimeType { get; set; } 
        public int? ProductId { get; set; }   
    }

}
