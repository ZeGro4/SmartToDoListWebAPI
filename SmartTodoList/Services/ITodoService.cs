using SmartTodoList.DTOs;
using SmartTodoList.Model;

namespace SmartTodoList.Services
{
    public interface ITodoService
    {
        Task<IEnumerable<TodoResponseDTO>> GetAllTodoItems();

        Task<TodoItem> CreateTodoItem(CreateTodoDTO createTodo);
        Task<bool> UpdateTodoItem(int id, UpdateTodoDTO item);

        Task<bool> DeleteTodoItem(int id);

        Task<bool> ToogleStatusTodo(int id);
    }
}
