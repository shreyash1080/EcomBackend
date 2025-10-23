using Core.Entities.EcomAdmin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces.EcomAdmin
{
    public interface IEcomAdminRepository
    {
        Task<IEnumerable<EcomAdminPromotionalContent>> GetEcomAdminPromotionalContentsAsync(string DisplayLocation);
    }
}
