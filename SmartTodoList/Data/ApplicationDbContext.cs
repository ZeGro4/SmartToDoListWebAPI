using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using SmartTodoList.Model;

namespace SmartTodoList.Data
{
    public class ApplicationDbContext: DbContext 
    {

        public DbSet<TodoItem> TodoItems => Set<TodoItem>();

        public DbSet<Category> Categories => Set<Category>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoItem>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.HasOne(t => t.Category)
                .WithMany(c => c.TodoItems)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(t => t.Id);
                
            });
                
        }
    }
}
