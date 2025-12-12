using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json;
using TODO2.Mapper;
using TODO2.Models;
using TODO2.Services;
using TODO2.ViewModels;

namespace TODO2.Controllers
{
    public class TodoController : Controller
    {
        ISessionManagerService session;
        
        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todo", HttpContext);
            ViewBag.count = list.Count;
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddMV vm)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();
            }
            else
            {
                list = session.Get<List<Todo>>("todo", HttpContext);
            }
            Todo todo = TodoMapper.GetTodoFromTodoAddMV(vm);
            list.Add(todo);

              session.Add("todos",list , HttpContext);
            return RedirectToAction(nameof(Index));
    }
    }
}