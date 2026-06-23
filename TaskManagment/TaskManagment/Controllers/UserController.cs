using Microsoft.AspNetCore.Mvc;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(CreateUserDto dto)
        {
            var result = _service.CreateUser(dto);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(_service.GetById(id));
        }

        [HttpGet("{id}/tasks")]
        public IActionResult GetUserWithTasks(int id)
        {
            var result = _service.GetUserWithTasks(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }
    }
}