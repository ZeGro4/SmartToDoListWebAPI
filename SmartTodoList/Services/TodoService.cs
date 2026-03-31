using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartTodoList.Data;
using SmartTodoList.DTOs;
using SmartTodoList.Model;

namespace SmartTodoList.Services
{
    public class TodoService : ITodoService
    {
        private readonly ApplicationDbContext dbContext;

        private readonly IMapper mapper;

        public TodoService(ApplicationDbContext dbContext, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<TodoResponseDTO>> GetAllTodoItems()
        {

            
                var alltodos = await dbContext.TodoItems
                   .Include(t => t.Category)
                   .OrderBy(t => t.CreatedDate)
                   .Select(a=> new TodoResponseDTO
                   {
                       Id = a.Id,
                       Title = a.Title,
                       Description = a.Description,
                       CreatedDate = a.CreatedDate,
                       DueDate = a.DueDate,
                       Category = a.Category,
                       IsComplited = a.IsComplited,
                       PriorityLevel = a.PriorityLevel,

                   })
                   .ToListAsync();
                Console.WriteLine(alltodos.FirstOrDefault(a => a.Id == 1));
            return alltodos;
            
        }

        public async Task<TodoItem> CreateTodoItem(CreateTodoDTO createTodo)
        {
            if(createTodo == null) 
                throw new ArgumentNullException("New todo is null");

            if (createTodo.CategoryID > 0) {

                   var category = await dbContext.Categories.AnyAsync(c=> c.Id == createTodo.CategoryID);

                    if(!category)
                    throw new Exception("Id todos has invalid value");
            }


            var todo = new TodoItem()
            {
                Title = createTodo.Title,
                Description = createTodo.Description,
                PriorityLevel = createTodo.PriorityLevel,
                IsComplited = false,
                CreatedDate = DateTime.Now,
                CategoryId = createTodo.CategoryID,
                
            };
            

            dbContext.TodoItems.Add(todo);
            await dbContext.SaveChangesAsync();
            return todo;

        }
        public async Task<bool> UpdateTodoItem(int id, UpdateTodoDTO item)
        {
            if (item == null) throw new ArgumentNullException("todo is null");

            var todo = await dbContext.TodoItems.FindAsync(id);
            if (todo == null)
            { 
                return false;
            }

            todo.Title = item.Title;
            todo.Description = item.Description;
            todo.PriorityLevel = item.PriorityLevel;
            todo.IsComplited = item.IsComplited;
            todo.CreatedDate = DateTime.Now;
            todo.DueDate = DateTime.Now;
            todo.CategoryId = item.CategoryId;

            dbContext.TodoItems.Update(todo);
            await dbContext.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteTodoItem(int id)
        {
            var todo = await dbContext.TodoItems.FirstOrDefaultAsync(t=> t.Id == id);

            if(todo == null)
            {
                return false;
            }

            dbContext.TodoItems.Remove(todo);

            await dbContext.SaveChangesAsync();

            return true;
        }


        public async Task<bool> ToogleStatusTodo(int id)
        {
            var todo = await dbContext.TodoItems.FirstOrDefaultAsync(t => t.Id == id);

            if (todo == null)
            {
                return false;
            }

            todo.IsComplited = !todo.IsComplited;
            await dbContext.SaveChangesAsync();
            return true;    
        }


       
    }
}
