using Application.Interfaces.EcomAdmin;
using Application.Models.AdminDashboard;
using Application.Models.EcomAdmin;
using Application.Models.Ecommerce;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce;
using Common.Response;
using Core.Entities;
using Core.Entities.Ecommerce;
using HotChocolate;
using HotChocolate.Authorization;
using Microsoft.Graph.Models;

namespace API.GraphQl.ECommerce
{
    [ExtendObjectType("Query")]
    public class QueryEcomAdmin
    {
        private readonly IEcomAdminService _ecomAdminService;

        public QueryEcomAdmin(IEcomAdminService ecomAdminService)// // Inject ProductService in constructor
        {
            _ecomAdminService = ecomAdminService;
            // _userService = userService;Implement letter IMP
        }

        [GraphQLName("GetEcomAdminPromotionalContentsAsync")]
        public async Task<ServiceResponse<List<EcomAdminPromotionalContentModel>>> GetEcomAdminPromotionalContentsAsync(string DisplayLocation)
    => await _ecomAdminService.GetEcomAdminPromotionalContentsAsync(DisplayLocation);
    }
}

