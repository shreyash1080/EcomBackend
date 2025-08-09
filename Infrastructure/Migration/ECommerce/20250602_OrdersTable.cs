using FluentMigrator;
using Microsoft.Graph.Models.Partners.Billing;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Infrastructure.Migration.Orders
{
    [FluentMigrator.Migration(20250602)]
    public class OrdersTable : FluentMigrator.Migration
    {
        public override void Up()
        {
            if (!Schema.Table("Orders").Exists())
            {
                Create.Table("Orders")
                    .WithColumn("Order_Id").AsInt64().PrimaryKey().Identity().NotNullable()
                    .WithColumn("Customer_Id").AsInt64().NotNullable()
                    .WithColumn("Order_Date").AsDateTime().NotNullable()
                    .WithColumn("Order_Status").AsString(50).NotNullable()
                    .WithColumn("Total_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Shipping_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Tax_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Discount_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Grand_Total").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Payment_Method").AsString(50).NotNullable()
                    .WithColumn("Payment_Status").AsString(50).NotNullable()
                    .WithColumn("Shipping_Method").AsString(100).Nullable()
                    .WithColumn("Tracking_Number").AsString(100).Nullable()
                    .WithColumn("Shipping_Address_Id").AsInt64().NotNullable()
                    .WithColumn("Billing_Address_Id").AsInt64().NotNullable()
                    .WithColumn("Notes").AsString(int.MaxValue).Nullable();
            }

            if (!Schema.Table("Order_Items").Exists())
            {
                Create.Table("Order_Items")
                    .WithColumn("Order_Item_Id").AsInt64().PrimaryKey().Identity().NotNullable()
                    .WithColumn("Order_Id").AsInt64().NotNullable()
                    .WithColumn("Product_Id").AsInt64().NotNullable()
                    .WithColumn("Quantity").AsInt32().NotNullable()
                    .WithColumn("Unit_Price").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Subtotal").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Discount_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Tax_Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Total_Price").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Variant_Id").AsInt64().Nullable();
            }

            if (!Schema.Table("Order_Status_History").Exists())
            {
                Create.Table("Order_Status_History")
                    .WithColumn("History_Id").AsInt64().PrimaryKey().Identity().NotNullable()
                    .WithColumn("Order_Id").AsInt64().NotNullable()
                    .WithColumn("Status").AsString(50).NotNullable()
                    .WithColumn("Status_Date").AsDateTime().NotNullable()
                    .WithColumn("Changed_By").AsString(100).NotNullable()
                    .WithColumn("Notes").AsString(int.MaxValue).Nullable();
            }

            if (!Schema.Table("Order_Payments").Exists())
            {
                Create.Table("Order_Payments")
                    .WithColumn("Payment_Id").AsInt64().PrimaryKey().Identity().NotNullable()
                    .WithColumn("Order_Id").AsInt64().NotNullable()
                    .WithColumn("Transaction_Id").AsString(100).NotNullable()
                    .WithColumn("Payment_Gateway").AsString(50).NotNullable()
                    .WithColumn("Amount").AsDecimal(18, 2).NotNullable()
                    .WithColumn("Payment_Date").AsDateTime().NotNullable()
                    .WithColumn("Payment_Status").AsString(50).NotNullable()
                    .WithColumn("Currency").AsString(3).NotNullable()
                    .WithColumn("Payment_Method_Details").AsString(int.MaxValue).Nullable();
            }

            if (!Schema.Table("Order_Addresses").Exists())
            {
                Create.Table("Order_Addresses")
                    .WithColumn("Address_Id").AsInt64().PrimaryKey().Identity().NotNullable()
                    .WithColumn("Order_Id").AsInt64().NotNullable()
                    .WithColumn("Address_Type").AsString(20).NotNullable()
                    .WithColumn("First_Name").AsString(100).NotNullable()
                    .WithColumn("Last_Name").AsString(100).NotNullable()
                    .WithColumn("Email").AsString(255).NotNullable()
                    .WithColumn("Phone").AsString(50).NotNullable()
                    .WithColumn("Address_Line1").AsString(255).NotNullable()
                    .WithColumn("Address_Line2").AsString(255).Nullable()
                    .WithColumn("City").AsString(100).NotNullable()
                    .WithColumn("State").AsString(100).NotNullable()
                    .WithColumn("Postal_Code").AsString(20).NotNullable()
                    .WithColumn("Country").AsString(100).NotNullable();
            }
            Create.ForeignKey("FK_OrderItems_Orders")
    .FromTable("Order_Items").ForeignColumn("Order_Id")
    .ToTable("Orders").PrimaryColumn("Order_Id");

            Create.ForeignKey("FK_StatusHistory_Orders")
                .FromTable("Order_Status_History").ForeignColumn("Order_Id")
                .ToTable("Orders").PrimaryColumn("Order_Id");

            Create.ForeignKey("FK_Payments_Orders")
                .FromTable("Order_Payments").ForeignColumn("Order_Id")
                .ToTable("Orders").PrimaryColumn("Order_Id");

            Create.ForeignKey("FK_Addresses_Orders")
                .FromTable("Order_Addresses").ForeignColumn("Order_Id")
                .ToTable("Orders").PrimaryColumn("Order_Id");

            Create.ForeignKey("FK_Orders_ShippingAddress")
                .FromTable("Orders").ForeignColumn("Shipping_Address_Id")
                .ToTable("Order_Addresses").PrimaryColumn("Address_Id");

            Create.ForeignKey("FK_Orders_BillingAddress")
                .FromTable("Orders").ForeignColumn("Billing_Address_Id")
                .ToTable("Order_Addresses").PrimaryColumn("Address_Id");
        }

        public override void Down()
        {
            // Drop the tables in reverse order of creation to maintain foreign key integrity
            if (Schema.Table("Order_Items").Exists())
            {
                Delete.Table("Order_Items");
            }
            if (Schema.Table("Order_Status_History").Exists())
            {
                Delete.Table("Order_Status_History");
            }
            if (Schema.Table("Order_Payments").Exists())
            {
                Delete.Table("Order_Payments");
            }
            if (Schema.Table("Order_Addresses").Exists())
            {
                Delete.Table("Order_Addresses");
            }
            if (Schema.Table("Orders").Exists())
            {
                Delete.Table("Orders");
            }
        }
    }
}


//1.Order Items to Orders (FK_OrderItems_Orders)
//Relationship: One - to - Many(One order can have multiple items)
//Why: Ensures that every order item belongs to a valid order. Prevents orphaned items that don't belong to any order.

//2. Status History to Orders (FK_StatusHistory_Orders)
//Relationship: One - to - Many(One order can have multiple status changes)
//Why: Tracks the complete lifecycle of an order while guaranteeing all status updates reference existing orders.

//3. Payments to Orders (FK_Payments_Orders)
//Relationship: One - to - Many(One order can have multiple payment attempts)
//Why: Ensures all payments are associated with valid orders and prevents financial records from being disconnected from orders.

//4. Addresses to Orders (FK_Addresses_Orders)
//Relationship: One - to - Many(One order can have multiple addresses - shipping / billing)
//Why: Maintains the connection between addresses and their associated orders, preserving customer delivery information.

//5. Orders to Shipping Address (FK_Orders_ShippingAddress)
//Relationship: Many - to - One(Many orders can share the same shipping address)
//Why: Enforces that every order has a valid shipping address record.

//6. Orders to Billing Address (FK_Orders_BillingAddress)
//Relationship: Many - to - One(Many orders can share the same billing address)
//Why: Ensures every order has a valid billing address for financial records.