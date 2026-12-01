using Microsoft.EntityFrameworkCore;
using ProjectManagement.Api.Contracts;
using ProjectManagement.Application.Abstractions;
using ProjectManagement.Application.Services;
using ProjectManagement.Infrastructure.Persistence;
using ProjectManagement.Infrastructure.Repositories;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string is missing");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});
builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();
builder.Services.AddScoped<TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/tasks", async (CreateTaskRequest request, TaskService taskService) =>
{
    try
    {
        var createdTask = await taskService.CreateTaskAsync(request.Id, request.ProjectId, request.Title);
        return Results.Created($"/tasks/{createdTask.Id}", createdTask);
    }
    catch (InvalidOperationException)
    {
        return Results.Conflict("Task with this ID already exists.");
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(ex.Message);
    }
    catch(DbUpdateException ex) 
    when(ex.InnerException is PostgresException pgEx && pgEx.SqlState == PostgresErrorCodes.ForeignKeyViolation)
    {
        return Results.BadRequest("The specified project does not exist.");
    }
}
);

app.MapGet("/tasks/{id:int}", async (int id, TaskService taskService) =>
{
    var task = await taskService.GetByIdAsync(id);

    if (task == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(task);
}
);

app.Run();