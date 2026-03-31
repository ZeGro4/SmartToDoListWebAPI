using SmartTodoList.Model;

namespace SmartTodoList.DTOs
{
    public class UpdateTodoDTO
    {
        public string Title { get; set; }

        public string Description { get; set; }


        public bool IsComplited { get; set; }

        public PriorityLevel PriorityLevel { get; set; }

        public int CategoryId { get; set; }

    }
}
