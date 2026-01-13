using TaskApi.Models;

namespace TaskApi.Services;

public class TaskService
{
    // Guarda tareas en memoria
    private readonly List<TaskItem> _tasks = new();
    private readonly ILogger<TaskService> _logger;
    private int _nextId = 1;

    public TaskService(ILogger<TaskService> logger)
    {
        _logger = logger;
    }

    // Obtiene todas las tareas
    public GenericResponse<List<TaskItem>> GetAll()
    {
        try
        {
            _logger.LogInformation("Consultando la lista de tareas");

            return new GenericResponse<List<TaskItem>>
            {
                Status = 200,
                Message = "Consultado con éxito",
                Payload = _tasks
            };
        }
        catch (Exception e)
        {
            return CreateErrorResponse<List<TaskItem>>(e);
        }
    }

    // Crea una nueva tarea
    public GenericResponse<TaskItem> Create(string title, string comments)
    {
        try
        {
            var task = CreateTask(title, comments);
            _tasks.Add(task);

            _logger.LogInformation(
                "Se creó la tarea {Title} con comentarios {Comments}",
                title,
                comments
            );

            return new GenericResponse<TaskItem>
            {
                Status = 200,
                Message = "Creado con éxito",
                Payload = task
            };
        }
        catch (Exception e)
        {
            return CreateErrorResponse<TaskItem>(e);
        }
    }

    // Marca una tarea como completada o no completada
    public GenericResponse<bool> Complete(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            _logger.LogWarning("No se encontró la tarea con id {Id}", id);

            return new GenericResponse<bool>
            {
                Status = 404,
                Message = "No se encontró el registro",
                Payload = false
            };
        }

        var newStatus = ToggleTaskStatus(task);

        _logger.LogInformation(
            "Se actualizó el estatus de la tarea {Id} a {Status}",
            id,
            newStatus
        );

        return new GenericResponse<bool>
        {
            Status = 200,
            Message = "Estado actualizado",
            Payload = newStatus
        };
    }

    // Métodos privados

    private TaskItem CreateTask(string title, string comments)
    {
        return new TaskItem
        {
            Id = _nextId++,
            Title = title,
            Comments = comments,
            IsCompleted = false
        };
    }

    private bool ToggleTaskStatus(TaskItem task)
    {
        task.IsCompleted = !task.IsCompleted;
        return task.IsCompleted;
    }

    private GenericResponse<T> CreateErrorResponse<T>(Exception e)
    {
        _logger.LogError(e, "No fue posible realizar la operación");

        return new GenericResponse<T>
        {
            Status = 400,
            Message = "No fue posible realizar la operación",
            Payload = default!
        };
    }
}
