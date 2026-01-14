using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ToDoNew.Data;
using ToDoNew.Models;
using ToDoNew.Models.DTO;
using ToDoNew.Repositories;
using ToDoNew.Services;

namespace ToDoNew.Controllers
{
    //[Authorize]
    public class ToDoController : Controller
    {
        // this is dependency injection 
        private readonly IToDoService _toDoService;
        private readonly UserManager<IdentityUser> _userManager;

        public ToDoController(IToDoService toDoService, UserManager<IdentityUser> userManager)
        {
            _toDoService = toDoService;
            _userManager = userManager;
        }




        //Display list of ToDos
        public IActionResult Index()
        {
            var username = _userManager.GetUserName(User);

            var todos = _toDoService.GetUserToDos(username);

            return View(todos);
        }

        //Display Create New ToDo Form
        public IActionResult Create()
        {
            return View();
        }

        //Handle HTTP Post for Create New ToDo
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create(ToDoDto todo)
        {
            if (!ModelState.IsValid)
                return View(todo);

            var username = _userManager.GetUserName(User);
            _toDoService.Create(todo, username);
            return  RedirectToAction("Index");

        }

        //Display Details of a Selected ToDo
        public IActionResult Details(int id)
        {
            var todo = _toDoService.GetToDoById(id);
            if (todo == null) 
                return NotFound();

            return View(todo);

        }

        //Display Edit Form for a Selected ToDo
        public IActionResult Edit(int id)
        {
            var todo = _toDoService.GetToDoById(id);
            if (todo == null)
                return NotFound();

            return View(todo);

        }

        //Handle HTTP Post for Edit ToDo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ToDo toDo)
        {
            var username = _userManager.GetUserName(User);
            var success = _toDoService.Update(id, toDo, username);
            if (!success)
                return Forbid();

            return RedirectToAction("Index");


        }

        //Display Delete Confirmation for a Selected ToDo
        public IActionResult Delete(int id)
        {
            var todo = _toDoService.GetToDoById(id);
            if( todo == null)
                return NotFound();

            return View(todo);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {

            var username = _userManager.GetUserName(User);
            var success = _toDoService.Delete(id, username);

            if (!success)
                return Forbid();

            return RedirectToAction("Index");
        }
    }
}
