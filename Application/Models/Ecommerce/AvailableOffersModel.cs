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
        public string OfferName { get; set; }
        public string? OfferDescription { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public decimal? MinPurchaseValue { get; set; }
        public int? MinPurchaseQuantity { get; set; }
        public string? OfferCode { get; set; }
        public bool IsForAllProducts { get; set; }
        public bool IsForCategory { get; set; }

        // MAJOR CHANGE: Replaced CategoryId with CategoryName
        public string? CategoryName { get; set; }

        public bool IsForProduct { get; set; }
        public int? ProductId { get; set; }
        public bool IsForBankCard { get; set; }
        public string? BankName { get; set; }
        public string? CardType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
