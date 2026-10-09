using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using ToDo.Api.Data;
using ToDo.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//Agrega el servicio para la conexión a la base de datos SQL Server
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/api/pendientes", async (AppDbContext dbContext) =>
{
    var toDoItems = await dbContext.ToDoItems.ToListAsync();
    return Results.Ok(toDoItems);
});

app.MapGet("/api/pendientes/{id:int}", async (int id, AppDbContext dbContext) =>
{ 

    
    var toDoItem = await dbContext.ToDoItems.FirstOrDefaultAsync(tdi => tdi.Id == id);
    if (toDoItem is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(toDoItem);
});

app.MapPost("/api/pendientes", async (ToDoItem toDoItem, AppDbContext dbContext) =>
{
    toDoItem.IsComplete = false;
    dbContext.ToDoItems.Add(toDoItem);
    await dbContext.SaveChangesAsync();
    return Results.Created($"/api/pendientes/{toDoItem.Id}", toDoItem);
});

app.Run();

