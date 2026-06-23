using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagment.DTOs;

namespace TaskManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public ApiResponse<int> CreateUser(CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.UserName))
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "UserName is required"
                };

            if (string.IsNullOrWhiteSpace(dto.Email))
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "Email is required"
                };

            if (_repo.ExistsByEmail(dto.Email))
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "Email already exists"
                };

            var id = _repo.Add(new User
            {
                UserName = dto.UserName,
                Email = dto.Email
            });

            return new ApiResponse<int>
            {
                Success = true,
                Message = "User created successfully",
                Data = id
            };
        }

        public ApiResponse<List<UserDto>> GetAll()
        {
            var users = _repo.GetAll();

            return new ApiResponse<List<UserDto>>
            {
                Success = true,
                Data = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Email = u.Email
                }).ToList()
            };
        }

        public ApiResponse<UserDto> GetById(int id)
        {
            var user = _repo.GetById(id);

            if (user == null)
                return new ApiResponse<UserDto>
                {
                    Success = false,
                    Message = "User not found"
                };

            return new ApiResponse<UserDto>
            {
                Success = true,
                Data = new UserDto
                {
                    UserId = user.UserId,
                    UserName = user.UserName,
                    Email = user.Email
                }
            };
        }

        public ApiResponse<UserWithTasksDto> GetUserWithTasks(int id)
        {
            var user = _repo.GetUserWithTasks(id);

            if (user == null)
                return new ApiResponse<UserWithTasksDto>
                {
                    Success = false,
                    Message = "User not found"
                };

            return new ApiResponse<UserWithTasksDto>
            {
                Success = true,
                Data = user
            };
        }
    }
}