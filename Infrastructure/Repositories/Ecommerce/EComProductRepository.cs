using Application.Models.Ecommerce.Orders;
using Common.Response;
using Core.Entities.Ecommerce;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Primitives;
using Microsoft.Graph.Models.Security;
using Newtonsoft.Json;
using System.Data;
using System.Text;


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
                        currentProduct?.ProductImages?.Add(productImage);
                    }

                    return currentProduct;
                },
                parameters,
                commandType: CommandType.StoredProcedure,
                splitOn: "ProductImageId"
            );

            return productDictionary.Values.ToList();
        }

        public async Task<IEnumerable<AvailableOffers>> GetAvailableOffers(int productId)
        {
            using var connection = new SqlConnection(_connectionString);

            try
            {
                await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@ProductId", productId, DbType.Int32);

                // QueryAsync returns IEnumerable<T>, convert to List<T>
                var offers = (await connection.QueryAsync<AvailableOffers>(
                    "sp_GetProductPageOffers",
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

                return offers;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception("An error occurred while accessing the database.", sqlEx);
            }
            catch (Exception ex)
            {
                throw new Exception("An unexpected error occurred.", ex);
            }
        }

        //Search Products using SQL FTS Feature
        public async Task<IEnumerable<SearchProduct>> SearchProductsAsync(string searchTerm)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            return await connection.QueryAsync<SearchProduct>(
                "sp_SearchProducts",
                new { SearchTerm = searchTerm },
                commandType: CommandType.StoredProcedure
            ) ?? Enumerable.Empty<SearchProduct>();
        }


        public async Task<PaginatedResult<EcomProductEntity>> GetProductsWithFilterAsync(
         ProductFilterInput filter,
         int page,
         int pageSize)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            var whereBuilder = new StringBuilder();
            string orderBy = " ORDER BY p.CreatedAt ASC ";//DEFAULT

            whereBuilder.Append("WHERE p.IsAvailable = 1 ");

            if (filter != null)
            {
                if (!string.IsNullOrEmpty(filter.SearchQuery))
                {
                    whereBuilder.Append("AND (p.Name LIKE @SearchQuery OR p.Category LIKE @SearchQuery OR p.Description LIKE @SearchQuery) ");
                    parameters.Add("SearchQuery", $"%{filter.SearchQuery}%");
                }

                if (filter.MinPrice.HasValue)
                {
                    whereBuilder.Append("AND p.Price >= @MinPrice ");
                    parameters.Add("MinPrice", filter.MinPrice);
                }

                if (filter.MaxPrice.HasValue)
                {
                    whereBuilder.Append("AND p.Price <= @MaxPrice ");
                    parameters.Add("MaxPrice", filter.MaxPrice);
                }

                if (filter.Attributes != null && filter.Attributes.Any())
                {
                    for (int i = 0; i < filter.Attributes.Count; i++)
                    {
                        var attr = filter.Attributes[i];
                        string keyParam = $"@Key{i}";
                        string valParam = $"@Values{i}";
                        if (attr.Key == "Rating")
                        {
                            int minRating = attr.Values.Select(v => int.Parse(v)).Min();
                            string ratingParam = $"@MinRating{i}";

                            whereBuilder.Append($@" AND EXISTS (
                                                    SELECT 1 FROM [Orders].[dbo].[ProductReviews] pr 
                                                    WHERE pr.ProductId = p.Id 
                                                    AND pr.RatingValue >= {ratingParam} 
                                                    )");

                            parameters.Add(ratingParam, minRating);
                            continue;
                        }

                        if (attr.Key == "Discount")
                        {
                            int minDiscount = attr.Values.Select(v => int.Parse(v)).Min();
                            string discountParam = $"@MinDiscount{i}";

                            whereBuilder.Append($@" AND p.Discount >= {discountParam} ");

                            parameters.Add(discountParam, minDiscount);
                            continue;
                        }
                        if(attr.Key == "Brand")
                        {
                            whereBuilder.Append($@" AND p.Supplier IN {valParam} ");
                            parameters.Add(valParam, attr.Values);
                            continue;
                        }
                        if(attr.Key == "Available")
                        {
                            bool isAvailable = attr.Values.Any(v => v.Equals("true", StringComparison.OrdinalIgnoreCase));
                            whereBuilder.Append(" AND p.Stock = 0");
                            continue;
                        }
                        if (attr.Key == "sortBy")
                        {
                            string sortOption = attr.Values.FirstOrDefault();
                            switch (sortOption)
                            {
                                case "1":
                                    orderBy = " ORDER BY p.Discount DESC ";
                                    break;
                                case "3": // Price: Low to High
                                    orderBy = " ORDER BY p.Price ASC ";
                                    break;
                                case "4": // Price: High to Low
                                    orderBy = " ORDER BY p.Price DESC ";
                                    break;
                                case "5": // Price: High to Low
                                    orderBy = " ORDER BY p.CreatedAt ASC ";
                                    break;
                                default:
                                    // fallback sort
                                    orderBy = " ORDER BY p.CreatedAt ASC ";
                                    break;
                            }
                            continue;
                        }
                        whereBuilder.Append($@" AND EXISTS (
                                                SELECT 1 FROM [ProductDb].[dbo].[ProductAttributes] pa 
                                                WHERE pa.ProductId = p.Id 
                                                AND pa.AttributeName = {keyParam} 
                                                AND pa.AttributeValue IN {valParam}
                                                ) ");

                        parameters.Add(keyParam, attr.Key);
                        parameters.Add(valParam, attr.Values);
                    }
                }
            }

            string whereClause = whereBuilder.ToString();

            string countSql = $"SELECT COUNT(*) FROM [ProductDb].[dbo].[Products] p {whereClause}";
            int totalRecords = await connection.ExecuteScalarAsync<int>(countSql, parameters);

            var query = new StringBuilder();
            query.Append($@"
                            SELECT 
                                p.[Id], p.[Name], p.[Price], p.[Description], p.[Category], 
                                p.[SkuId], p.[Supplier], p.[Discount], p.[ProductImageId],p.[AvgRating],p.[ReviewCount],i.[Id],
                                i.[MimeType], i.[ImageData]
                            FROM [ProductDb].[dbo].[Products] p
                            LEFT JOIN [ProductDb].[dbo].[ProductImages] i ON p.ProductImageId = i.Id
                            {whereClause}
                            {orderBy}
                            OFFSET @Skip ROWS FETCH NEXT @Limit ROWS ONLY");

            parameters.Add("Skip", (page - 1) * pageSize);
            parameters.Add("Limit", pageSize);
            var productDictionary = new Dictionary<int?, EcomProductEntity>();
            var products = await connection.QueryAsync<EcomProductEntity, EcomProductImageEntity, EcomProductEntity>(
       query.ToString(),
       (product, productImage) =>
       {
           if (product?.Id == null) return null;

           if (!productDictionary.TryGetValue(product.Id.Value, out var currentProduct))
           {
               currentProduct = product;
               currentProduct.ProductImages = new List<EcomProductImageEntity>();
               productDictionary.Add(currentProduct.Id.Value, currentProduct);
           }

           if (productImage != null && productImage.Id > 0)
           {
               currentProduct.ProductImages.Add(productImage);
           }

           return currentProduct;
       },
       parameters,
       splitOn: "Id"
   );

            return new PaginatedResult<EcomProductEntity>
            {
                Items = productDictionary.Values.ToList(),
                TotalCount = totalRecords,
                PageNumber = page,
                PageSize = pageSize
            };
        }

    }
}