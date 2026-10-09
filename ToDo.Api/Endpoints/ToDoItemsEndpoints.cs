using System.Runtime.CompilerServices;
using ToDo.Api.Data;
using ToDo.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ToDo.Api.Endpoints
{
    public static class ToDoItemsEndpoints
    {
        public static void MapTodoItemsEndpoint(this IEndpointRouteBuilder routes)
        {
            var toDoItemsEndpoint = routes.MapGroup("/api/pendientes").WithTags("Pendientes");


            toDoItemsEndpoint.MapGet("/", async (AppDbContext dbContext) =>
            {
                var toDoItems = await dbContext.ToDoItems.ToListAsync();
                return Results.Ok(toDoItems);
            });

            toDoItemsEndpoint.MapGet("/{id:int}", async (int id, AppDbContext dbContext) =>
            {


                var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == id);
                if (toDoItem is null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(toDoItem);
            });


            toDoItemsEndpoint.MapPost("/", async (ToDoItem toDoItem, AppDbContext dbContext) =>
            {
                toDoItem.IsComplete = false;
                dbContext.ToDoItems.Add(toDoItem);
                await dbContext.SaveChangesAsync();
                return Results.Created($"/api/pendientes/{toDoItem.Id}", toDoItem);
            });

            toDoItemsEndpoint.MapPut("/{id}",
                async (AppDbContext dbContext, ToDoItem item) =>
                {
                    var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == item.Id);
                    if (toDoItem is null)
                    {
                        return Results.NotFound();
                    }
                    dbContext.ToDoItems.Attach(item);
                    dbContext.ToDoItems.Entry(item).State = EntityState.Modified;
                    await dbContext.SaveChangesAsync();
                    return Results.NoContent();
                });

            toDoItemsEndpoint.MapDelete("/{id:int}",
                async (int id, AppDbContext dbContext) =>
                {
                    var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == id);
                    if (toDoItem is null)
                    {
                        return Results.NotFound();
                    }
                    dbContext.ToDoItems.Remove(toDoItem);
                    await dbContext.SaveChangesAsync();
                    return Results.NoContent();
                });
        }

        //private async Task<Results<ToDoItem>> GetAllTodoItems(AppDbContext dbContext)
        //{
            
        //}
    }
}
