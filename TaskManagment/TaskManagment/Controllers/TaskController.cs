using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/tasks")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _service;

        public TaskController(ITaskService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(int id) => Ok(_service.GetById(id));

        [HttpGet("search")]
        public IActionResult Search(string name) => Ok(_service.Search(name));

        [HttpPost]
        public IActionResult Create(CreateTaskItemDto dto) => Ok(_service.Create(dto));

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateTaskItemDto dto) => Ok(_service.Update(id, dto));

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) => Ok(_service.Delete(id));

        [HttpPut("{id}/status")]
        public IActionResult ChangeStatus(int id, ChangeStatusDto dto) => Ok(_service.ChangeStatus(id, dto));
    }
}