using AsyncTask.Application.Interfaces;
using AsyncTask.Application.Queue;
using AsyncTask.Application.Services;
using AsyncTask.BackgroundWorkers;
using AsyncTask.Infrastructure;
using AsyncTask.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<TaskDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Services
builder.Services.AddScoped<ITaskService, TaskService>();

// Queue
builder.Services.AddSingleton<ITaskQueue, TaskQueue>();

// Worker
builder.Services.AddHostedService<TaskWorker>();

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();