using Core.Entities.Ecommerce;
using Core.Interfaces.Ecommerce;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Graph.Models;
using Newtonsoft.Json;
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

        public async Task<EcomProductEntity> GetEcomProductByIdAsync(int productId)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@productId", productId, DbType.Int32);
            var productDict = new Dictionary<int, EcomProductEntity>();

            var products = await connection.QueryAsync<EcomProductEntity, EcomProductImageEntity, EcomProductEntity>(
                "GetProductById",
                (p, img) =>
                {
                    if (!productDict.TryGetValue(p.Id.Value, out var currentProduct))
                    {
                        currentProduct = p;
                        currentProduct.ProductImages = new List<EcomProductImageEntity>();
                        productDict.Add(p.Id.Value, currentProduct);
                    }

                    if (img != null)
                    {
                        currentProduct.ProductImages.Add(img);
                    }

                    return currentProduct;
                },
                parameters,
                commandType: CommandType.StoredProcedure,
                splitOn: "ImageId"
            );

            return productDict.Values.FirstOrDefault();

        }

        public async Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(List<string> categories, int limit)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@Categories", JsonConvert.SerializeObject(categories), DbType.String);
            parameters.Add("@Limit", limit, DbType.Int32);

            var productDictionary = new Dictionary<int, EcomProductEntity>();

            var products = await connection.QueryAsync<EcomProductEntity, EcomProductImageEntity, EcomProductEntity>(
                "GetProductsEcom",
                (product, productImage) =>
                {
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

            return productDictionary.Values.ToList();
        }

    }
}