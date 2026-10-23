using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using ToDo.Api.Data;
using ToDo.Api.DTOx;
using ToDo.Api.Models;
using ToDoAPI.EndPoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Agrega el servicio para la conexión a la base de datos SQL Server
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidation();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddAutoMapper (cfg =>
{ 
    cfg.CreateMap<CreateToDoItemDto, ToDoItem>();
    cfg.CreateMap<ToDoItem, ToDoItemDto>();
    cfg.CreateMap<UpdateToDoItemDto, ToDoItem>();
});

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapToDoItemsEndpoint();

//var toDoItemsEndpoint = app.MapGroup("/api/pendientes").WithTags("Pendientes");

//toDoItemsEndpoint.MapGet("/", async (AppDbContext dbContext) =>
//{
//    var toDoItems = await dbContext.ToDoItems.ToListAsync();
//    return Results.Ok(toDoItems);
//});

//toDoItemsEndpoint.MapGet("/{id:int}", async (int id, AppDbContext dbContext) =>
//{


//    var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == id);
//    if (toDoItem is null)
//    {
//        return Results.NotFound();
//    }
//    return Results.Ok(toDoItem);
//});


//toDoItemsEndpoint.MapPost("/api/pendientes", async (ToDoItem toDoItem, AppDbContext dbContext) =>
//{
//    toDoItem.IsComplete = false;
//    dbContext.ToDoItems.Add(toDoItem);
//    await dbContext.SaveChangesAsync();
//    return Results.Created($"/api/pendientes/{toDoItem.Id}", toDoItem);
//});

//toDoItemsEndpoint.MapPut("/api/pendientes/{id:int}",
//    async (AppDbContext dbContext, ToDoItem item) =>
//{
//    var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == item.Id);
//    if (toDoItem is null)
//    {
//        return Results.NotFound();
//    }
//    dbContext.ToDoItems.Attach(item);
//    dbContext.ToDoItems.Entry(item).State = EntityState.Modified;
//    await dbContext.SaveChangesAsync();
//    return Results.NoContent();
//});

//toDoItemsEndpoint.MapDelete("/api/pendientes/{id}",
//    async (int id, AppDbContext dbContext) =>
//    {
//        var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == id);
//        if (toDoItem is null)
//        {
//            return Results.NotFound();
//        }
//        dbContext.ToDoItems.Remove(toDoItem);
//        await dbContext.SaveChangesAsync();
//        return Results.NoContent();
//    });
app.Run();


