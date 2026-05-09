using Microsoft.EntityFrameworkCore;

using StudentAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DbContextC>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();