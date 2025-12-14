using Core.Entities.AdminDashboard;
using Core.Interfaces.AdminDashboard;
using Dapper;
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

        public async Task<Product> AddProductAsync(Product product)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            using var command = new SqlCommand("AddProduct", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Description", (object)product.Description ?? DBNull.Value);
            command.Parameters.AddWithValue("@Stock", product.Stock);
            command.Parameters.AddWithValue("@IsAvailable", product.IsAvailable);
            command.Parameters.AddWithValue("@Category", (object)product.Category ?? DBNull.Value);
            command.Parameters.AddWithValue("@SkuId", (object)product.SkuID ?? DBNull.Value);
            command.Parameters.AddWithValue("@Supplier", (object)product.Supplier ?? DBNull.Value);
            command.Parameters.AddWithValue("@Discount", product.Discount);
            command.Parameters.AddWithValue("@UserID", product.UserId);
            command.Parameters.AddWithValue("@ProductImageId", (object)product.ProductImageId ?? DBNull.Value);

            using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Product
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                    Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                    Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                    IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                    Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                    SkuID = reader.IsDBNull(reader.GetOrdinal("SkuId")) ? null : reader.GetString(reader.GetOrdinal("SkuId")),
                    Supplier = reader.IsDBNull(reader.GetOrdinal("Supplier")) ? null : reader.GetString(reader.GetOrdinal("Supplier")),
                    Discount = reader.GetDecimal(reader.GetOrdinal("Discount")),
                    UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                    ProductImageId = reader.IsDBNull(reader.GetOrdinal("ProductImageId")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("ProductImageId")),
                };
            }

            return null;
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