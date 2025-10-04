using FluentMigrator;
namespace Infrastructure.Migration.ECommerce
{
    [Migration(20250928)]
    public class CreateEcomUsersTable : FluentMigrator.Migration
    {
        public override void Up()
        {
            // Only create the table if it does not exist
            if (!Schema.Table("Ecomusers").Exists())
            {
                Create.Table("Ecomusers")
                    .WithColumn("user_id").AsInt32().PrimaryKey().Identity()
                    .WithColumn("email").AsString(255).NotNullable()
                    .WithColumn("password_hash").AsString(255).NotNullable()
                    .WithColumn("created_at").AsDateTime().NotNullable()
                    .WithColumn("updated_at").AsDateTime().NotNullable()
                    .WithColumn("first_name").AsString(50).Nullable()
                    .WithColumn("last_name").AsString(50).Nullable();
            }
        }

        public override void Down()
        {
            // Only drop the table if it exists
            if (Schema.Table("Ecomusers").Exists())
            {
                Delete.Table("Ecomusers");
            }
        }
    }

}