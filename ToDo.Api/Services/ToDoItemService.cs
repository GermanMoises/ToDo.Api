using ToDo.Api.DTOx;
using ToDo.Api.Models;
using ToDo.Api.Repositories;

namespace ToDo.Api.Services
{
    public class ToDoItemService : IToDoItemsService
    {
        private readonly IRepository<ToDoItem> _repository;
        public ToDoItemService(
            IRepository<ToDoItem> repository)
        {
            _repository = repository;
        }
        public async Task<ToDoItemDto?> AddAsync(CreateToDoItemDto createToDoItemDto)
        {
            var toDoItem = new ToDoItem()
            {
                Name = createToDoItemDto.Name,
                IsComplete = false
            };

            await _repository.Add(toDoItem);
            await _repository.Save();

            var toDoItemDto = new ToDoItemDto()
            {
                Id = toDoItem.Id,
                Name = toDoItem.Name,
                IsCompleted = toDoItem.IsComplete
            };
            return toDoItemDto;
        }

        public async Task <bool> DeleteAsync(int id)
        {
            var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return false;
            }
            await _repository.Delete(toDoItem);
            await _repository.Save();
            return true;
        }

        public  async Task<IEnumerable<ToDoItemDto>> GetAllAsync()
        {
            var toDoItems =  await _repository.GetAll();
            return toDoItems.Select(
                i => new ToDoItemDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    IsCompleted = i.IsComplete
                });
        }

        public async Task<ToDoItemDto?> GetByIdAsync(int id)
        {
            var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return null;
            }
            return new ToDoItemDto
            {
                Id = toDoItem.Id,
                Name = toDoItem.Name,
                IsCompleted = toDoItem.IsComplete
            };
        }

        public async Task<bool> UpdateAsync( int id ,UpdateToDoItemDto updateToDoItemDto)
        {
          var toDoItem = await _repository.GetById(id);
            if (toDoItem == null)
            {
                return false;
            }
            toDoItem.Name = updateToDoItemDto.Name;
            toDoItem.IsComplete = updateToDoItemDto.IsCompleted;
            await _repository.Update(toDoItem);
            await _repository.Save();
            return true;
        }

    }
}
