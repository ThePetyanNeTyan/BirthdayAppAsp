using BirthdayApp.Db.Models;

namespace BirthdayApp.Db
{
    public interface IUsersRepository
    {
        Task<List<User>> GetAllUsers();
        Task<List<User>> GetUsersWithBirth();
        Task Add(User user);
        Task Update(User user);
        Task Delete(int id);
    }
}