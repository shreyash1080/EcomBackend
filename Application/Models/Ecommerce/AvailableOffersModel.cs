using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models.Ecommerce
{
    public class AvailableOffersModel
    {
        public int OfferId { get; set; }
        public string OfferName { get; set; } = string.Empty;
        public string? OfferCode { get; set; }
        public decimal OfferPercentage { get; set; }
        public bool IsCommon { get; set; } = false;
        public bool IsForCategory { get; set; } = false;
        public int? CategoryId { get; set; }
        public bool IsForProduct { get; set; } = false;
        public int? ProductId { get; set; }
        public bool IsForSupplier { get; set; } = false;
        public int? SupplierId { get; set; }
        public bool IsCardOffer { get; set; } = false;
        public string? CardName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? MinPurchaseAmount { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CategoryName { get; set; }
    }
}
