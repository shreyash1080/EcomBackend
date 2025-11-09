using Core.Entities.Ecommerce.data;

namespace Core.Interfaces.Ecommerce.Users
{
    public interface IEcomUserRepository
    {
        Task<Address> AddUserAddressAsync(Address address);
    }
}