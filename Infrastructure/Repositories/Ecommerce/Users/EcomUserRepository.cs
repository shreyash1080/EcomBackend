using Core.Entities.Ecommerce.data;
using Core.Interfaces.Ecommerce.Users;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

//Manage User Data - Address, Profiles etc.
namespace Infrastructure.Repositories.Ecommerce.Users
{
    public class EcomUserRepository : IEcomUserRepository
    {
        private readonly UsersContext _usersContext;

        public EcomUserRepository(UsersContext usersContext)
        {
            _usersContext = usersContext;
        }

        public async Task<Address> AddUserAddressAsync(Address address)
        {
            try
            {
                await _usersContext.Addresses.AddAsync(address);
                _usersContext.SaveChanges();
                return address;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the order.", ex);
            }
        }
    }
}