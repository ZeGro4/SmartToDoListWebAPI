using Microsoft.AspNetCore.Mvc;
using SmartTodoList.Data;
using SmartTodoList.DTOs;
using SmartTodoList.Helpers;
using SmartTodoList.Services;

namespace SmartTodoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : Controller
    {
        ApplicationDbContext dbContext;
        ITodoService todoService;

        public TodosController(ApplicationDbContext dbContext, ITodoService todoService)
        {
            this.dbContext = dbContext;
            this.todoService = todoService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllTodos()
        {
            try
            {
                var todos = await todoService.GetAllTodoItems();

                return Ok(todos);
            }
            catch (Exception ex) {

                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] CreateTodoDTO createTodoDTO)
        {

            if (!ModelState.IsValid) { 
                return BadRequest(ModelState);
            }

            try
            {
                var todo = await todoService.CreateTodoItem(createTodoDTO);

                return Ok(todo);
            }
            catch (Exception ex) {
                return NotFound(ex.Message);

            } 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] UpdateTodoDTO updateTodoDTO) { 
        
            if(!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var result = await todoService.UpdateTodoItem(id, updateTodoDTO);
     

                if(result) return NoContent();
                else return NotFound();

            }
            catch (Exception ex) {
                return NotFound(ex.Message);

            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id) {

            var succes = await todoService.DeleteTodoItem(id);

            if(!succes) return NotFound("Нет такого todo");

            return NoContent();

        }

        [HttpGet("page")]
        public async Task<IActionResult> GetPaginationPage([FromQuery] PaginationParams parametrs) { 
        
                var source = dbContext.TodoItems.AsQueryable();                    
                var paginationResult = PaginationHelper.GetPaginationList(source, parametrs);

            foreach (var item in paginationResult.source) { 
            
            }

                return Ok(paginationResult.source);
        
        }

    }
}
