namespace SmartTodoList.Model
{
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }   

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsComplited { get; set; } = false;

        public PriorityLevel PriorityLevel { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; }
    }
}
