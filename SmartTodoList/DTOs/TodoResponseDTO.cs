using SmartTodoList.Model;
namespace SmartTodoList.DTOs
{
    public class TodoResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }   
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsComplited { get; set; } = false;

        public PriorityLevel PriorityLevel { get; set; }

        public Category Category { get; set; }
    }
}
