using TaskManagementAPI.Models;
using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(int id);
        int Add(User user);
        bool ExistsByEmail(string email);
        bool Exists(int id);

        // ✅ NEW
        UserWithTasksDto GetUserWithTasks(int id);
    }
}