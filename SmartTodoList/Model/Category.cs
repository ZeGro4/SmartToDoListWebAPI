using System.ComponentModel.DataAnnotations.Schema;

namespace SmartTodoList.Model
{
    [Table("Category")]
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public ICollection<TodoItem> TodoItems { get; set; }
    }
}
