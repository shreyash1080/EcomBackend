using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class ProductImageModel
    {
        public int? Id { get; set; }
        public byte[]? ImageData { get; set; }
        public string? MimeType { get; set; }
        public int? ProductId { get; set; }
    }

    public class GetProductImageModel
    {
        public int? Id { get; set; }
        public string? ImageData { get; set; }
        public string? MimeType { get; set; }
        public int? ProductId { get; set; }
    }


}
