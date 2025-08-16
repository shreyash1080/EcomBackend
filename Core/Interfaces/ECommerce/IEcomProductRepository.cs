using Core.Entities.AdminDashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.AdminDashboard
{
    public interface IEcomProductRepository
    {
        Task<IEnumerable<EcomProductEntity>> GetEcomProductsAsync(string category, int limit);
    }

}
