namespace TaskManagement.Core.Interface
{
  
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskItem>> GetAllAsync(bool? isCompleted, string? sortBy);

        Task<TaskItem?> GetByIdAsync(int id);
        Task<TaskItem> AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
    }
}