using Application.Models.Ecommerce;
using Common.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ECommerce
{
    public interface IEcomProductService
    {

        Task<ServiceResponse<List<EcomProductModel>>> GetEcomProductsAsync(List<string> category, int limit);
    }
}
