using TaskManagementAPI.Models;

namespace TaskManagementAPI.Repositories
{
    public interface ITaskRepository
    {
        List<TaskItem> GetAll();
        TaskItem GetById(int id);
        List<TaskItem> Search(string name);
        int Add(TaskItem task);
        bool Update(TaskItem task);
        bool Delete(int id);
        bool UpdateStatus(int id, string status);
        bool Exists(int id);
    }
}