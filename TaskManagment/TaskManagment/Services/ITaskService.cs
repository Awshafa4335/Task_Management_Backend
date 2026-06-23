using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Services
{
    public interface ITaskService
    {
        ApiResponse<List<TaskItemResponseDto>> GetAll();
        ApiResponse<TaskItemResponseDto> GetById(int id);
        ApiResponse<List<TaskItemResponseDto>> Search(string name);
        ApiResponse<int> Create(CreateTaskItemDto dto);
        ApiResponse<bool> Update(int id, UpdateTaskItemDto dto);
        ApiResponse<bool> Delete(int id);
        ApiResponse<bool> ChangeStatus(int id, ChangeStatusDto dto);
    }
}