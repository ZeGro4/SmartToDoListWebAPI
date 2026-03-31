using Microsoft.AspNetCore.Mvc;
using SmartTodoList.Data;
using SmartTodoList.Model;

namespace SmartTodoList.Controllers
{
    public class HomeController : Controller
    {
        ApplicationDbContext dbcontext;
        public HomeController(ApplicationDbContext applicationDbContext) {

            dbcontext = applicationDbContext;
        }
        public async Task<IActionResult> Index()
        {

            //var category = new Category() { Name = "Base"};


            //await dbcontext.Categories.AddAsync(category);

            //await dbcontext.SaveChangesAsync(); 

            //var todos = new TodoItem()
            //{
            //    Title = "Home",
            //    Description = "This is test Description",
            //    CreatedDate = DateTime.Now,
            //    IsComplited = false,
            //    PriorityLevel = PriorityLevel.Medium,
            //    CategoryId = 1

            //};

            //await dbcontext.TodoItems.AddAsync(todos);
            //await dbcontext.SaveChangesAsync();
            

            

            return StatusCode(200, new
            {
                res = "savedItem"
                
            });
        }
    }
}
