using Core.Entities.Ecommerce.data;


namespace Core.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserLoginAsync(string email, string password);
        Task<User> AddUsersAsync(User user);

    }
}
