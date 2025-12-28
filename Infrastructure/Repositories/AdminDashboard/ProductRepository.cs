using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;
using Core.Interfaces.AdminDashboard;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SendGrid;
using System.Data;

namespace Infrastructure.Repositories.AdminDashboard
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;
        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public async Task<List<Product>> GetProductsAsync(int userID)
        {
            var products = new List<Product>(); 

            using (var connection = new SqlConnection(_connectionString))
            {
              
                await connection.OpenAsync();

                var command = new SqlCommand("SELECT Id,Name,CreatedAt,Description,Stock,IsAvailable, Category,Price,SkuId,Supplier,Discount, ProductImageId FROM Products WHERE UserID = @UserId", connection);

                command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int) { Value = userID });

                // ExecuteReaderAsync runs the query and provides a reader for streaming rows from the database.
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        products.Add(new Product
                        {
                            Id = reader.GetInt32("Id"), 
                            Name = reader.GetString("Name"),
                            Price = reader.IsDBNull("Price") ? 0 : reader.GetDecimal("Price"), 
                            CreatedAt = reader.IsDBNull("CreatedAt") ? null : reader.GetDateTime("CreatedAt"), 
                            Description = reader.IsDBNull("Description") ? null : reader.GetString("Description"),
                            Stock = reader.IsDBNull("Stock") ? 0 : reader.GetInt32("Stock"),
                            IsAvailable = reader.IsDBNull("IsAvailable") ? false : reader.GetBoolean("IsAvailable"), 
                            Category = reader.IsDBNull("Category") ? null : reader.GetString("Category"), 
                            SkuID = reader.IsDBNull("SkuId") ? null : reader.GetString("SkuId"), 
                            Supplier = reader.IsDBNull("Supplier") ? null : reader.GetString("Supplier"), 
                            Discount = reader.IsDBNull("Discount") ? 0 : reader.GetDecimal("Discount"), 
                            ProductImageId = reader.IsDBNull(reader.GetOrdinal("ProductImageId")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("ProductImageId")),
                        });
                    }
                }
            }
            return products;
        }

        public async Task<int> AddProductAsync(Product product,IEnumerable<ProductAttributes>? attributes)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var cmd = new SqlCommand("AddProduct", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Product UDT
            var productTable = new DataTable();
            productTable.Columns.Add("Name", typeof(string));
            productTable.Columns.Add("Price", typeof(decimal));
            productTable.Columns.Add("Description", typeof(string));
            productTable.Columns.Add("Stock", typeof(int));
            productTable.Columns.Add("IsAvailable", typeof(bool));
            productTable.Columns.Add("Category", typeof(string));
            productTable.Columns.Add("SkuId", typeof(string));
            productTable.Columns.Add("Supplier", typeof(string));
            productTable.Columns.Add("Discount", typeof(decimal));
            productTable.Columns.Add("UserID", typeof(int));
            productTable.Columns.Add("ProductImageId", typeof(int));

            productTable.Rows.Add(
                product.Name, product.Price, product.Description,
                product.Stock, product.IsAvailable, product.Category,
                product.SkuID, product.Supplier, product.Discount,
                product.UserId, product.ProductImageId
            );


            var productParam = cmd.Parameters.AddWithValue("@Product", productTable);
            productParam.SqlDbType = SqlDbType.Structured;
            productParam.TypeName = "dbo.ProductUDT"; // Add this line


            // Attribute UDT
            var attrTable = new DataTable();
            attrTable.Columns.Add("AttributeName", typeof(string));
            attrTable.Columns.Add("AttributeValue", typeof(string));

            if (attributes != null)
                foreach (var a in attributes)
                    attrTable.Rows.Add(a.AttributeName, a.AttributeValue);
            var attrParam = cmd.Parameters.AddWithValue("@Attributes", attrTable);
            attrParam.SqlDbType = SqlDbType.Structured;
            attrParam.TypeName = "dbo.ProductAttributeUDT";

            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }



        public async Task<Product?> DeleteProductAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("sp_DeleteProduct", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name"))
                };
            }

            return null; // if no rows deleted
        }

        public async Task<Product> UpdateProductRepositoryAsync(Product m)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var updated = await conn.QuerySingleOrDefaultAsync<Product>(
                "UpdateProduct",
                new
                {
                    m.Id,
                    m.Name,
                    m.Price,
                    m.Description,
                    m.Stock,
                    m.IsAvailable,
                    m.Category,
                    m.SkuID,
                    m.Supplier,
                    m.Discount
                },
                commandType: CommandType.StoredProcedure);

            return updated;
        }

        public async Task<ProductImage> AddProductImageAsync(ProductImage productImage)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@ImageData", productImage.ImageData, DbType.Binary);
            parameters.Add("@MimeType", productImage.MimeType, DbType.String);
            parameters.Add("@ProductId", productImage.ProductId, DbType.Int32);
            parameters.Add("@NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync("AddProductImage", parameters, commandType: CommandType.StoredProcedure);

            productImage.Id = parameters.Get<int>("@NewId");
            return productImage;
        }

        public async Task<int> GetSellerIdByProductIdAsync(long productId)
        {
        using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            using var command = new SqlCommand("SELECT UserID  FROM Products WHERE Id = @ProductId", connection);
            command.Parameters.Add(new SqlParameter("@ProductId", SqlDbType.Int) { Value = productId });
            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);

        }

        public async Task<Product> GetProductByOrderIdAsync(long orderId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                        SELECT TOP 1 
                            p.Id,
                            p.Name,
                            p.Description,
                            p.Category,
                            p.Supplier,
                            p.SkuId,
                            pi.ImageData,
                            pi.MimeType
                        FROM ProductDb.dbo.Products p
                        JOIN ProductDb.dbo.ProductImages pi ON p.ProductImageId = pi.Id
                        JOIN OrdersDb.dbo.OrderItems o ON o.ProductId = p.Id
                        WHERE o.OrderId = @OrderId
                    ";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add(new SqlParameter("@OrderId", SqlDbType.BigInt) { Value = orderId });

            using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            // Map Product
            var product = new Product
            {
                Id = reader["Id"] as int?,
                Name = reader["Name"]?.ToString(),
                Description = reader["Description"]?.ToString(),
                Category = reader["Category"]?.ToString(),
                Supplier = reader["Supplier"]?.ToString(),
                SkuID = reader["SkuId"]?.ToString(),
                ProductImages = new List<ProductImage>()
            };

            var image = new ProductImage
            {
                Id = (int)(reader["ProductImageId"]),
                ImageData = reader["ImageData"] as byte[],
                MimeType = reader["MimeType"]?.ToString()
            };

            product.ProductImages.Add(image);

            return product;
        }

    }
}