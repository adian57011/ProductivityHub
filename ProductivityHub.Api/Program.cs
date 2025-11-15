using Microsoft.EntityFrameworkCore;
using ProductivityHub.CommonUtility.Utility.Implementations;
using ProductivityHub.CommonUtility.Utility.Interface;
using ProductivityHub.Infrastructure.Contexts;
using ProductivityHub.Infrastructure.Repositories.Implementations;
using ProductivityHub.Infrastructure.Repositories.Interfaces;
using ProductivityHub.Service.Services.Implementations;
using ProductivityHub.Service.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
// context //
builder.Services.AddDbContext<ProductivityHubContext>(options => options
.UseSqlServer(builder.Configuration.GetConnectionString("DatabaseConnection")));

// utility // 
builder.Services.AddScoped<IObjectMapper,ObjectMapper>();



// Services
builder.Services.AddScoped<IActivityService, ActivityService>();


// Repositories
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
