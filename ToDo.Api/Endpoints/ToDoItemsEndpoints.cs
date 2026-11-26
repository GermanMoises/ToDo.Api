using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using ToDo.Api.Data;
using ToDo.Api.DTOx;
using ToDo.Api.Models;


namespace ToDoAPI.EndPoints
{
    public static class ToDoItemsEndpoints
    {
        public static void MapToDoItemsEndpoint(this IEndpointRouteBuilder routes)
        {
            var toDoItemsEndpoints = routes.MapGroup("/api/pendientes")  
                .WithTags("Pendientes");
            toDoItemsEndpoints.MapGet("/", GetAllToDoIems);
            toDoItemsEndpoints.MapGet("/{id:int}", GetToDoItemById);
            toDoItemsEndpoints.MapPost("/", CreateToDoItem);
            toDoItemsEndpoints.MapPut("/{id:int}", UpdateToDoItem);
            toDoItemsEndpoints.MapDelete("/{id:int}", DeleteToDoItem);
        }

        private async static Task<IResult> GetAllToDoIems(AppDbContext dbContext, IMapper mapper)
        {
            var toDoItemDtos = await dbContext
            .ToDoItems.Select(p => new ToDoItemDto
            {
                Id = p.Id,
                Name = p.Name,
                IsCompleted = p.IsComplete
            })

            .Select(p=> mapper.Map<ToDoItemDto>(p))           
            .ToListAsync();

          
            return Results.Ok(toDoItemDtos);
        } 

        private async static Task<IResult> GetToDoItemById(AppDbContext dbContext, IMapper mapper,int id)
        {
            var toDoItem = await dbContext
            .ToDoItems
            .FirstOrDefaultAsync(tdi => tdi.Id == id);
            if (toDoItem is null)
            {
                return Results.NotFound();
            }
          
            var toDoItemDto = mapper.Map<ToDoItemDto>(toDoItem);
            return Results.Ok(toDoItemDto);
        }

        private async static Task<IResult> CreateToDoItem(
            
            CreateToDoItemDto createToDoItemDto, 
            AppDbContext dbContext,
            IMapper mapper)
        {
          
            var toDoItem = mapper.Map<ToDoItem>(createToDoItemDto);
            toDoItem.IsComplete = false;
            await dbContext.ToDoItems.AddAsync(toDoItem);
            await dbContext.SaveChangesAsync();

         
            var todoitemdto = mapper.Map<ToDoItemDto>(toDoItem);
            return Results
                .Created(
                    $"/api/pendientes/{toDoItem.Id}", toDoItem);
        }

        private static async Task<IResult> UpdateToDoItem(
            AppDbContext dbContext,
            int id, 
            UpdateToDoItemDto item,
            IMapper mapper)
        {
            var toDoItem = await dbContext
            .ToDoItems
            .FirstOrDefaultAsync(tdi => tdi.Id == id);
            if (toDoItem is null)
            {
                return Results.NotFound();
            }

            toDoItem.Name = item.Name;
            toDoItem.IsComplete = item.IsCompleted;

            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        }

        private static async Task<IResult> DeleteToDoItem(
            int id,
            AppDbContext dbContext)
        {
            var toDoItem = await dbContext
            .ToDoItems
            .FirstOrDefaultAsync(tdi => tdi.Id == id);
            if (toDoItem is null)
            {
                return Results.NotFound();
            }
            dbContext.ToDoItems.Remove(toDoItem);
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        }
    }
}