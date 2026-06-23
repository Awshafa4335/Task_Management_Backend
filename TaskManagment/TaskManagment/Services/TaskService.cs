using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;

namespace TaskManagementAPI.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;
        private readonly IUserRepository _userRepo;

        public TaskService(ITaskRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        public ApiResponse<List<TaskItemResponseDto>> GetAll()
        {
            var data = _repo.GetAll().Select(Map).ToList();

            return new ApiResponse<List<TaskItemResponseDto>>
            {
                Success = true,
                Data = data
            };
        }

        public ApiResponse<TaskItemResponseDto> GetById(int id)
        {
            var task = _repo.GetById(id);
            if (task == null)
                return new ApiResponse<TaskItemResponseDto> { Success = false, Message = "Not found" };

            return new ApiResponse<TaskItemResponseDto>
            {
                Success = true,
                Data = Map(task)
            };
        }

        public ApiResponse<List<TaskItemResponseDto>> Search(string name)
        {
            var data = _repo.Search(name).Select(Map).ToList();

            return new ApiResponse<List<TaskItemResponseDto>>
            {
                Success = true,
                Data = data
            };
        }

        public ApiResponse<int> Create(CreateTaskItemDto dto)
        {
            if (!_userRepo.Exists(dto.UserId))
                return new ApiResponse<int> { Success = false, Message = "User not found" };

            var id = _repo.Add(new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserId = dto.UserId
            });

            return new ApiResponse<int>
            {
                Success = true,
                Message = "Task created",
                Data = id
            };
        }

        public ApiResponse<bool> Update(int id, UpdateTaskItemDto dto)
        {
            if (!_repo.Exists(id))
                return new ApiResponse<bool> { Success = false, Message = "Task not found" };

            var success = _repo.Update(new TaskItem
            {
                TaskId = id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserId = dto.UserId
            });

            return new ApiResponse<bool> { Success = true, Data = success };
        }

        public ApiResponse<bool> Delete(int id)
        {
            if (!_repo.Exists(id))
                return new ApiResponse<bool> { Success = false, Message = "Not found" };

            return new ApiResponse<bool>
            {
                Success = true,
                Data = _repo.Delete(id)
            };
        }

        public ApiResponse<bool> ChangeStatus(int id, ChangeStatusDto dto)
        {
            if (!_repo.Exists(id))
                return new ApiResponse<bool> { Success = false, Message = "Not found" };

            return new ApiResponse<bool>
            {
                Success = true,
                Data = _repo.UpdateStatus(id, dto.Status)
            };
        }

        private TaskItemResponseDto Map(TaskItem t)
        {
            return new TaskItemResponseDto
            {
                TaskId = t.TaskId,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedDate = t.CreatedDate,
                UserId = t.UserId,
                UserName = t.UserName
            };
        }
    }
}