using Application.Models.Ecommerce.Orders;
using Core.Entities.Ecommerce.data;
using Core.Entities.Ecommerce.Data;
using Core.Entities.Ecommerce.Data.OrdersDb;
using Core.Interfaces.Ecommerce.Users;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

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
                //Check No of Addresses for User if more than 5 then throw exception
                var userAddressCount = await _usersContext.Addresses
                    .CountAsync(a => a.UserId == address.UserId);
                if (userAddressCount >= 3)
                {
                    throw new Exception("User cannot have more than 3 addresses.");
                }

                 await _usersContext.Addresses.AddAsync(address);
                _usersContext.SaveChanges();
                return address;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while creating the order.", ex);
            }
        }

        public async Task<List<Address>> GetUserAddressesAsync(long userId)
        {
            try
            {
                return await _usersContext.Addresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving user addresses.", ex);
            }
        }



    }
}