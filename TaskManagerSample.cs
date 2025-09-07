using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ThirdEyeHealth
{
    public class TaskItem
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public TaskItem(string title)
        {
            Id = Guid.NewGuid();
            Title = title;
            IsCompleted = false;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkComplete()
        {
            IsCompleted = true;
        }
    }

    public class TaskService
    {
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public Task<TaskItem> AddTaskAsync(string title)
        {
            var task = new TaskItem(title);
            _tasks.Add(task);
            return Task.FromResult(task);
        }

        public Task<List<TaskItem>> GetAllAsync()
        {
            return Task.FromResult(_tasks.ToList());
        }

        public Task<TaskItem?> GetByIdAsync(Guid id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            return Task.FromResult(task);
        }

        public Task<bool> MarkCompleteAsync(Guid id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return Task.FromResult(false);

            task.MarkComplete();
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return Task.FromResult(false);

            _tasks.Remove(task);
            return Task.FromResult(true);
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            var service = new TaskService();

            var task1 = await service.AddTaskAsync("Learn C# .NET Core");
            var task2 = await service.AddTaskAsync("Build iOS App with Swift");

            Console.WriteLine("=== All Tasks ===");
            var tasks = await service.GetAllAsync();
            foreach (var t in tasks)
            {
                Console.WriteLine($"{t.Title} - Completed: {t.IsCompleted}");
            }

            await service.MarkCompleteAsync(task1.Id);

            Console.WriteLine("\n=== After Completing One Task ===");
            tasks = await service.GetAllAsync();
            foreach (var t in tasks)
            {
                Console.WriteLine($"{t.Title} - Completed: {t.IsCompleted}");
            }
        }
    }
}