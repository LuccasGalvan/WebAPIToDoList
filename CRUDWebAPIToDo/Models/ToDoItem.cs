namespace CRUDWebAPIToDo.Models
{
    public class ToDoItem
    {
        public int Id { get; set; }
        public String Title { get; set; } = string.Empty;
        public String Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsCompleted { get; set; }
    }
}
