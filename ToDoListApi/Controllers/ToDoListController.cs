using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListApi.Data;
using ToDoListApi.Models;

namespace ToDoListApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoListController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ToDoListController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetToDoList()
        {
            var todolists = _context.TodoLists.ToList();

            return Ok(todolists);
        }

        [HttpGet("{id}")]
        public IActionResult GetToDoList(int id)
        {
            var todolist = _context.TodoLists.Find(id);

            if (todolist == null)
                return NotFound();

            return Ok(todolist);


        }

        [HttpPost]
        public IActionResult AddTodolist(Todolist todolist)
        {
              _context.TodoLists.Add(todolist);
            _context.SaveChanges();

            return Ok(todolist);


        }

        [HttpPut("{id}")]
        public IActionResult UpdateTodolist(int id, Todolist todolist)
        {
            var existingTodolist = _context.TodoLists.Find(id);

            if (existingTodolist == null)
                return NotFound();

            existingTodolist.Title = todolist.Title;
            existingTodolist.Description = todolist.Description;
            existingTodolist.IsCompleted = todolist.IsCompleted;
            existingTodolist.DueDate = todolist.DueDate;

            _context.SaveChanges();

            return Ok(existingTodolist);
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteTodolist(int id)
        {
            var Todolist = _context.TodoLists.Find(id);

            if (Todolist == null)
                return NotFound();

            _context.TodoLists.Remove(Todolist);
            _context.SaveChanges();

            return Ok("ToDoList Deleted successfully!");
        }
    }
}
