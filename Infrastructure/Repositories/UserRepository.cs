using Core.Entities.Ecommerce.data;
using Core.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories
{
    //DB Name - Users
    //Tabele Name - users   
    public class UserRepository : IUserRepository
    {
        private readonly UsersContext _usersContext;

        public UserRepository(UsersContext usersContext)
        {
            _usersContext = usersContext;
        }


        public async Task<User?> GetUserLoginAsync(string email, string password)
        {
            try
            {
                // 1. Find the user by their email address ONLY
                var user = await _usersContext.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    return null; // User not found
                }

                // 3. Verify the password using BCrypt
                // This is the same logic from your first (correct) example.
                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    return null; // Invalid password
                }

                return user;
            }
            catch (Exception ex)
            {
                // Log the exception
                throw new Exception("An error occurred while retrieving user login.", ex);
            }
        }

        public async Task<User?> AddUsersAsync(User user)
        {
            try
            {
                var existingUser = await _usersContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email);
                if (existingUser != null)
                {
                    return null;
                }


                await _usersContext.Users.AddAsync(user);
                await _usersContext.SaveChangesAsync();
                return user;
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx &&
                    (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    throw new InvalidOperationException("This email address is already in use.");
                }

                throw new Exception($"Database error creating user: {ex.InnerException?.Message}", ex);
            }
        }

    }
}
