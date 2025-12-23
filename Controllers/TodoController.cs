using Microsoft.AspNetCore.Mvc;
using CICD_APP_CORE.Models;

namespace CICD_APP_CORE.Controllers
{
    public class TodoController : Controller
    {
        private static readonly List<Todo> Todos = new List<Todo>();
        private static int id = 0;

        // get all todos
        [HttpGet]
        public IActionResult Index()
        {
            // list of todos is being passed to view
            return View(Todos);
        }


        // add todo 
        [HttpPost]
        public IActionResult Index(string title)
        {
            if (!string.IsNullOrEmpty(title))
            {
                Todos.Add(new Todo { Id = id++, Title = title });
            }
            return RedirectToAction("Index");
        }
    }
}
