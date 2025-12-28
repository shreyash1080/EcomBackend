using Core.Entities.AdminDashboard;
using Core.Entities.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.AdminDashboard
{
    public interface IProductRepository
    {
        Task<List<Product>> GetProductsAsync(int UserId);
        Task<int> AddProductAsync(Product product, IEnumerable<ProductAttributes>? attributes);
        Task<Product> DeleteProductAsync(int productId);
        Task<Product> UpdateProductRepositoryAsync(Product productModel);

        Task<ProductImage> AddProductImageAsync(ProductImage productImage);

        Task<int> GetSellerIdByProductIdAsync(long productId);
    }

}
