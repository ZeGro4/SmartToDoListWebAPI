using SmartTodoList.Model;

namespace SmartTodoList.DTOs
{
    public class CreateTodoDTO
    {
        public string Title { get; set; }   

        public string Description { get; set; }

        public PriorityLevel PriorityLevel { get; set; }
        public int CategoryID { get; set; }
    }
}
