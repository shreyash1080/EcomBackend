using FluentMigrator;
namespace Infrastructure.Migrations.ECommerce
{
    [Migration(2025093001)]
    public class CreateAvailableOffersTable : FluentMigrator.Migration
    {
        public override void Up()
        {
            if (!Schema.Table("AvailableOffers").Exists())
            {
                Create.Table("AvailableOffers")
                    .WithColumn("OfferId").AsInt32().PrimaryKey().Identity()
                    .WithColumn("OfferName").AsString(255).NotNullable()
                    .WithColumn("OfferCode").AsString(50).Nullable()
                    .WithColumn("OfferPercentage").AsDecimal(5, 2).NotNullable()
                    .WithColumn("IsCommon").AsBoolean().NotNullable().WithDefaultValue(false)
                    .WithColumn("IsForCategory").AsBoolean().NotNullable().WithDefaultValue(false)
                    .WithColumn("CategoryId").AsInt32().Nullable()
                    .WithColumn("IsForProduct").AsBoolean().NotNullable().WithDefaultValue(false)
                    .WithColumn("ProductId").AsInt32().Nullable()
                    .WithColumn("IsForSupplier").AsBoolean().NotNullable().WithDefaultValue(false)
                    .WithColumn("SupplierId").AsInt32().Nullable()
                    .WithColumn("IsCardOffer").AsBoolean().NotNullable().WithDefaultValue(false)
                    .WithColumn("CardName").AsString(100).Nullable()
                    .WithColumn("StartDate").AsDateTime().NotNullable()
                    .WithColumn("EndDate").AsDateTime().Nullable()
                    .WithColumn("MinPurchaseAmount").AsDecimal(19, 5).Nullable()
                    .WithColumn("MaxDiscountAmount").AsDecimal(19, 5).Nullable()
                    .WithColumn("CreatedAt").AsDateTime().NotNullable()
                    .WithColumn("UpdatedAt").AsDateTime().NotNullable()
                    .WithColumn("CategoryName").AsString(255).Nullable();
            }
        }

        public override void Down()
        {
            if (Schema.Table("AvailableOffers").Exists())
            {
                Delete.Table("AvailableOffers");
            }
        }

    }
}