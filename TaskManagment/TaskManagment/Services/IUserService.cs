using TaskManagementAPI.DTOs;
using TaskManagment.DTOs;

namespace TaskManagementAPI.Services
{
    public interface IUserService
    {
        ApiResponse<int> CreateUser(CreateUserDto dto);
        ApiResponse<List<UserDto>> GetAll();
        ApiResponse<UserDto> GetById(int id);

        // ✅ NEW
        ApiResponse<UserWithTasksDto> GetUserWithTasks(int id);
    }
}