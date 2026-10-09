using Microsoft.EntityFrameworkCore;
using ToDo.Api.Models;

namespace ToDo.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ToDoItem>()
                .HasData(new ToDoItem()
                { Id = 1,
                    Name = "Pendiente 1",
                    IsComplete = false 
                });
            modelBuilder.Entity<ToDoItem>()
                .HasData(new ToDoItem()
                {
                    Id = 2,
                    Name = "Pendiente 2",
                    IsComplete = true
                });
            modelBuilder.Entity<ToDoItem>()
                .HasData(new ToDoItem()
                {
                    Id = 3,
                    Name = "Pendiente 3",
                    IsComplete = false
                });


        }

        public DbSet<ToDoItem> ToDoItems { get; set; }
    }
}
