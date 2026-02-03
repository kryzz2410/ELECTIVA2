using ELECTIVA2.Models;

namespace ELECTIVA2.interfaces
{
    public interface ITaskServices
    {

        void AddTask(TaskModel task);
        IEnumerable<TaskModel> GetAllTasks();
        TaskModel GetTask(int id);
        void UpdateTask(TaskModel task);
        void DeleteTask(int id);
    }
}
