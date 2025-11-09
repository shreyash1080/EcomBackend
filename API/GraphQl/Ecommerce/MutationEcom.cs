using Application.Interfaces.AdminDashboard;
using Application.Interfaces.ECommerce.Users;
using Application.Models;
using Application.Models.Ecommerce.Users;
using Application.Service.UserService;
using Application.Services.AdminDashboard;
using Application.Services.ECommerce.Users;
using Common.Response;

namespace API.GraphQl.ECommerce
{
    [ExtendObjectType(Name = "Mutation")] // Link to the root Mutation type
    public class MutationEcom
    {
        [GraphQLName("AddEcomUsersAsync")]
        public async Task<ServiceResponse<ResponseUserModel>> AddEcomUsersAsync(
             UserModel userInput,
             [Service] IUserServices userService) 
        {
            return await userService.AddUsersAsync(userInput);
        }

        public async Task<ServiceResponse<AddressModel>> AddAddressAsync(
            AddressModel address,
            [Service] IEcomUserServices ecomUserService)
        {
            return await ecomUserService.AddAddressAsync(address);
        }
    }
}
