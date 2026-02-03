using Microsoft.AspNetCore.Mvc;
using ELECTIVA2.interfaces;
using ELECTIVA2.Models;

namespace ELECTIVA2.Controllers
{
    [ApiController]
    [Route("api/task")]
    public class TareasController : ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TareasController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        // POST: /api/task
        [HttpPost]
        public ActionResult<TaskModel> CreateTask([FromBody] TaskModel request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("El título es obligatorio.");
            }

            // If IsCompleted not provided, default to false (pending)
            // The service will set Id
            _taskServices.AddTask(request);

            // Return 201 Created with location header
            return CreatedAtAction(nameof(GetTask), new { id = request.Id }, request);
        }

        // Helper GET to support CreatedAtAction
        [HttpGet("{id}")]
        public ActionResult<TaskModel> GetTask(int id)
        {
            var task = _taskServices.GetTask(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        // GET: /api/task
        [HttpGet]
        public ActionResult<IEnumerable<TaskModel>> GetAll()
        {
            var tasks = _taskServices.GetAllTasks();
            return Ok(tasks);
        }

        // PUT: /api/task/{id}
        [HttpPut("{id}")]
        public ActionResult UpdateTask(int id, [FromBody] TaskModel request)
        {
            if (request == null)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("El título es obligatorio.");
            }

            var existing = _taskServices.GetTask(id);
            if (existing == null) return NotFound();

            // Ensure the request has the correct id
            request.Id = id;

            _taskServices.UpdateTask(request);

            return NoContent();
        }

        // DELETE: /api/tareas/{id}
        [HttpDelete("{id}")]
        public ActionResult DeleteTask(int id)
        {
            var existing = _taskServices.GetTask(id);
            if (existing == null) return NotFound();

            _taskServices.DeleteTask(id);
            return NoContent();
        }

        // PATCH: /api/tareas/{id}/completar
        [HttpPatch("{id}/completar")]
        public ActionResult CompleteTask(int id)
        {
            var existing = _taskServices.GetTask(id);
            if (existing == null) return NotFound();

            if (existing.IsCompleted) return BadRequest("La tarea ya está completada.");

            existing.IsCompleted = true;
            _taskServices.UpdateTask(existing);

            return NoContent();
        }
    }
}
