using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TODO2.Mapper;
using TODO2.Models;
using TODO2.Services;
using TODO2.ViewModels;
using TODO2.Filters;

namespace TODO2.Controllers
{
    [AuthFilter]
    [ThemeFilter]
    [LoggingFilter]
    public class TodoController : Controller
    {
        ISessionManagerService session;

        public TodoController(ISessionManagerService session)
        {
            this.session = session;
        }

        public IActionResult Index()
        {
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            // ViewBag.Theme est maintenant disponible هنا
            return View(list);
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
                return View(vm);
            }

            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);

            Todo todo = TodoMapper.GetTodoFromTodoAddMV(vm);
            list.Add(todo);

            session.Add("todos", list, HttpContext);
            return RedirectToAction(nameof(Index));
        }
    }
}