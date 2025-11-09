using Application.Models.EcomAdmin;
using Common.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.EcomAdmin
{
    public interface IEcomAdminService
    {
        Task<ServiceResponse<List<EcomAdminPromotionalContentModel>>> GetEcomAdminPromotionalContentsAsync(string DisplayLocation);
    }
}
