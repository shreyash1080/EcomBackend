using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce.Reviews
{
    public class ReviewImageModel
    {
        public int ImageId { get; set; }

        public int ReviewId { get; set; }

        public byte[] ImageData { get; set; } = null!;

        public string MimeType { get; set; } = null!;

        public ProductReviewModel productReviewModel { get; set; }
    }
}
