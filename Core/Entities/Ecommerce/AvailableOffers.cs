namespace Core.Entities.Ecommerce
{
    public class AvailableOffers
    {
            public int OfferId { get; set; }
            public string OfferName { get; set; } = string.Empty;
            public string OfferType { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public bool IsActive { get; set; } = true;
            public bool IsCommon { get; set; }
            public int? ProductId { get; set; }
            public string? CategoryName { get; set; }
            public string? SupplierName { get; set; }
            public string? CardName { get; set; }
            public ICollection<OfferTier> OfferTiers { get; set; } = new List<OfferTier>();
    }
     public class OfferTier
    {
        public int TierId { get; set; }
        public int OfferId { get; set; }
        public int? MinQuantity { get; set; }
        public decimal? MinPurchaseAmount { get; set; }
        public string DiscountType { get; set; } = string.Empty;
        public decimal DiscountValue { get; set; }
        public decimal? MaxDiscountAmount { get; set; }
        public string? Description { get; set; }
        public AvailableOffers Offer { get; set; } = null!;
    }
}
