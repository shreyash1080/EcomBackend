using Core.Entities.AdminDashboard;
using Core.Interfaces.AdminDashboard;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories.Ecommerce
{
    public class EComProductRepository : IEcomProductRepository
    {
        private readonly string _connectionString;

        public EComProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(string category, int limit)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@Category", category, DbType.String);
            parameters.Add("@Limit", limit, DbType.Int32);

            var productDictionary = new Dictionary<int, EcomProductEntity>();

            // This query is correct and maps the one-to-many relationship.
            var products = await connection.QueryAsync<EcomProductEntity, EcomProductImageEntity, EcomProductEntity>(
                "GetProductsEcom",
                (product, productImage) =>
                {
                    // Ensure product and its Id are not null before processing.
                    if (product?.Id == null) return null;

                    if (!productDictionary.TryGetValue(product.Id.Value, out var currentProduct))
                    {
                        currentProduct = product;
                        currentProduct.ProductImages = new List<EcomProductImageEntity>();
                        productDictionary.Add(currentProduct.Id.Value, currentProduct);
                    }

                    if (productImage != null)
                    {
                        currentProduct.ProductImages.Add(productImage);
                    }

                    return currentProduct;
                },
                parameters,
                commandType: CommandType.StoredProcedure,
                splitOn: "ProductImageId"
            );

            // THE FIX IS HERE: Convert the dictionary values to a List before returning.
            return productDictionary.Values.ToList();
        }
    }
}