using BirthdayApp.Db.Models;
using Microsoft.EntityFrameworkCore;

namespace BirthdayApp.Db
{
    public class UsersRepository(DatabaseContext databaseContext) : IUsersRepository
    {
        public async Task<List<User>> GetAllUsers()
        {
            return await databaseContext.Users.ToListAsync();
        }

        public Task<List<User>> GetUsersWithBirth()
        {
            var today = DateTimeOffset.UtcNow;
            var tomorrow = today.AddDays(1);
            var yesterday = today.AddDays(-1);

            var result = databaseContext.Users.Where(x =>
                x.Birthday.Month == today.Month && x.Birthday.Day == today.Day ||
                x.Birthday.Month == tomorrow.Month && x.Birthday.Day == tomorrow.Day ||
                x.Birthday.Month == yesterday.Month && x.Birthday.Day == yesterday.Day).ToListAsync();

            return result;
        }

        public async Task Add(User user)
        {
            databaseContext.Users.Add(user);
            await databaseContext.SaveChangesAsync();
        }

        public async Task Update(User user)
        {
            databaseContext.Users.Update(user);
            await databaseContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var user = databaseContext.Users.FirstOrDefault(x => x.Id == id);

            if (user != null)
            {
                databaseContext.Users.Remove(user);
                await databaseContext.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }
        }
    }
}