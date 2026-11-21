using ProjectManagement.Api.Contracts;
using ProjectManagement.Application.Abstractions;
using ProjectManagement.Application.Services;
using ProjectManagement.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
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
}
);

app.MapGet("/tasks/{id:int}", async (int id, ITaskRepository repository) =>
{
    var task = await repository.GetByIdAsync(id);

    if (task == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(task);
}
);

app.Run();