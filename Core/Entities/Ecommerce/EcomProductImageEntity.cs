using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities.AdminDashboard
{
        public class EcomProductImageEntity
    {
            public int Id { get; set; }

            // Image data as byte array
            public byte[]? ImageData { get; set; }

            // MIME type, e.g., "image/jpeg"
            public string? MimeType { get; set; }

            // Foreign key to Product
            public int? ProductId { get; set; }

            // Navigation property back to Product
            public virtual EcomProductEntity? Product { get; set; }
        }
}
