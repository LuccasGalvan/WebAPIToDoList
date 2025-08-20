using Microsoft.EntityFrameworkCore;
using CRUDWebAPIToDo.Models;

namespace CRUDWebAPIToDo.Data
{
    public class ToDoContext : DbContext
    {
        public DbSet<ToDoItem> ToDoItems { get; set; }

        public ToDoContext(DbContextOptions<ToDoContext> options) : base(options)
        {

        }

    }
}
