using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ToDoNew.Models;
using ToDoNew.Models.DTO;
using ToDoNew.Services;

namespace ToDoNew.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoApiController : ControllerBase
    {
        private readonly IToDoService _toDoService;
        private readonly UserManager<IdentityUser> _userManager;

        public ToDoApiController(IToDoService toDoService, UserManager<IdentityUser> userManager)
        {
            _toDoService = toDoService;
            _userManager = userManager;
        }
        // GET: api/ToDoApi
        [HttpGet]
        public IActionResult GetAll() 
        {
            var username = _userManager.GetUserName(User);
            var todos = _toDoService.GetUserToDos(username);
            return Ok(todos);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _toDoService.GetToDoById(id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }
        [HttpPost]
        public IActionResult Create(ToDoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var username = _userManager.GetUserName(User);
            _toDoService.Create(dto, username);
            return CreatedAtAction(nameof(GetById), new { id = dto }, dto);
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, ToDo todo)
        {
            var username = _userManager.GetUserName(User);
            var success = _toDoService.Update(id, todo, username);

            if (!success)
            {
                return Forbid();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id) 
        {
            var username = _userManager.GetUserName(User);
            var success = _toDoService.Delete(id, username);
            if (!success)
            {
                return Forbid();
            }
            return NoContent();
        }

    }
}
