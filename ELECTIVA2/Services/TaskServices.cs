using System;
using System.Collections.Generic;
using System.Linq;
using ELECTIVA2.interfaces;
using ELECTIVA2.Models;

namespace ELECTIVA2.Services
{
    public class TaskServices : ITaskServices
    {
        // In-memory static store so data persists across requests during app lifetime
        private static readonly List<TaskModel> _tasks = new();
        private static int _nextId = 1;
        private static readonly object _lock = new();

        public void AddTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            lock (_lock)
            {
                task.Id = _nextId++;
                // Ensure a created task starts as pending unless explicitly set
                task.IsCompleted = task.IsCompleted;
                _tasks.Add(task);
            }
        }

        public void DeleteTask(int id)
        {
            lock (_lock)
            {
                var existing = _tasks.FirstOrDefault(t => t.Id == id);
                if (existing != null)
                {
                    _tasks.Remove(existing);
                }
            }
        }

        public IEnumerable<TaskModel> GetAllTasks()
        {
            lock (_lock)
            {
                return _tasks.ToList();
            }
        }

        public TaskModel GetTask(int id)
        {
            lock (_lock)
            {
                return _tasks.FirstOrDefault(t => t.Id == id);
            }
        }

        public void UpdateTask(TaskModel task)
        {
            if (task == null) throw new ArgumentNullException(nameof(task));

            lock (_lock)
            {
                var existing = _tasks.FirstOrDefault(t => t.Id == task.Id);
                if (existing != null)
                {
                    existing.Title = task.Title;
                    existing.Description = task.Description;
                    existing.IsCompleted = task.IsCompleted;
                }
            }
        }
    }
}
