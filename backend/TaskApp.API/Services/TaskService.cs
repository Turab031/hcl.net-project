using TaskApp.API.Models;
using TaskApp.API.Repositories;

namespace TaskApp.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _repository.GetAllTasksAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _repository.GetTaskByIdAsync(id);
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            task.CreatedAt = DateTime.UtcNow;
            return await _repository.AddTaskAsync(task);
        }

        public async Task<bool> UpdateTaskAsync(int id, TaskItem task)
        {
            if (id != task.Id)
            {
                return false;
            }

            if (!await _repository.TaskExistsAsync(id))
            {
                return false;
            }

            await _repository.UpdateTaskAsync(task);
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            if (!await _repository.TaskExistsAsync(id))
            {
                return false;
            }

            await _repository.DeleteTaskAsync(id);
            return true;
        }
    }
}
