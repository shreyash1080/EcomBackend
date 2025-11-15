using Application.Models;
using Application.Models.Ecommerce.Users;
using Common.Response;

namespace Application.Interfaces.ECommerce.Users
{
    public interface IUserServices
    {
        Task<string> GetUserLoginServiceAsync(string email, string password, string expectedRole);
        Task<ServiceResponse<ResponseUserModel>> AddUsersAsync(UserModel userInput);
    }
    public interface IEcomUserServices
    {
        Task<ServiceResponse<List<AddressModel>>> GetUserAddressesAsync(long userId);
        Task<ServiceResponse<AddressModel>> AddAddressAsync(AddressModel address);

    }
}
