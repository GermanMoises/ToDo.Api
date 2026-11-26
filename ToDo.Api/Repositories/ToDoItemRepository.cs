using Microsoft.EntityFrameworkCore;
using ToDo.Api.Data;
using ToDo.Api.Models;

namespace ToDo.Api.Repositories
{
    public class ToDoItemRepository : IRepository<ToDoItem>
    {
        private readonly AppDbContext _dbContext;
        public ToDoItemRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Add(ToDoItem item)
        {
            await _dbContext.ToDoItems.AddAsync(item);
        }

        public async Task Delete(ToDoItem item)
        {
            
           _dbContext.ToDoItems.Remove(item);
        
        }

        public async Task<IEnumerable<ToDoItem>> GetAll()
        {
            return await _dbContext
                .ToDoItems
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ToDoItem?> GetById(int id)
        {
            return await _dbContext
                .ToDoItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => id == i.Id);
        }

        public async Task Save()
        {
          await  _dbContext.SaveChangesAsync();
            
        }

        public async Task Update(ToDoItem toDoItem)
        {
            var item =
                await _dbContext
                .ToDoItems
                .FirstOrDefaultAsync(i => i.Id == toDoItem.Id);
            if (item != null)
            {
                item.Name = toDoItem.Name;
                item.IsComplete = toDoItem.IsComplete;
                
            }   
        }
    }
}
