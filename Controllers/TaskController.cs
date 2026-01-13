using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
	private readonly TaskService _service;

	public TasksController(TaskService service)
	{
		_service = service;
	}

	// GET: api/tasks
	[HttpGet]
	public ActionResult<GenericResponse<List<TaskItem>>> GetAll()
	{
		return Ok(_service.GetAll());
	}

	// POST: api/tasks
	[HttpPost]
	public ActionResult<GenericResponse<TaskItem>> Create([FromBody] CreateTaskRequest request)
	{
		var task = _service.Create(request.Title, request.Comments);
		return Ok(task);
	}

	// PUT: api/tasks/{id}/complete
	[HttpPut("{id}/complete")]
	public ActionResult<GenericResponse<bool>> Complete(int id)
	{
		var result = _service.Complete(id);

		if (result.Status == 404)
			return NotFound(result);

		return Ok(result);
	}
}

public class CreateTaskRequest
{
	[Required]
	[MinLength(4)]
	[MaxLength(30)]
	public string Title { get; set; } = string.Empty;

	public string Comments { get; set; } = string.Empty;
}
