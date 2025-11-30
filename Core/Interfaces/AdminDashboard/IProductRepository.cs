using Core.Entities.AdminDashboard;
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
        Task<Product> AddProductAsync(Product product);
        Task<Product> DeleteProductAsync(int productId);
        Task<Product> UpdateProductRepositoryAsync(Product productModel);

        Task<ProductImage> AddProductImageAsync(ProductImage productImage);

        Task<int> GetSellerIdByProductIdAsync(long productId);
    }

}
