using Core.Entities.Ecommerce.data;

namespace Core.Interfaces.Ecommerce.Users
{
    public interface IEcomUserRepository
    {
        Task<List<Address>> GetUserAddressesAsync(long userId);
        Task<Address> AddUserAddressAsync(Address address);
    }
}