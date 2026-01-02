using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Migrations.AdminDashboard
{
    [FluentMigrator.Migration(20250810)]
    public class CreateImageTable : FluentMigrator.Migration
    {
        public override void Up()
        {
            if (!Schema.Table("ProductImages").Exists())
            {
                Create.Table("ProductImages")
                    .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                    .WithColumn("ImageData").AsBinary()
                    .WithColumn("MimeType").AsString(100).NotNullable()
                    .WithColumn("ProductId").AsInt32().NotNullable();
            }
            // Add foreign key constraint ProductImages.ProductId -> Products.Id
            Create.ForeignKey("FK_ProductImages_Products")
                .FromTable("ProductImages").ForeignColumn("ProductId")
                .ToTable("Products").PrimaryColumn("Id");
        }

        public override void Down()
        {
            if (Schema.Table("ProductImages").Exists())
            {
                Delete.ForeignKey("FK_ProductImages_Products").OnTable("ProductImages");
                Delete.Table("ProductImages");
            }

        }
    }
}
