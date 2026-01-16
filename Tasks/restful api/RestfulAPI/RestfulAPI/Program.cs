using Microsoft.EntityFrameworkCore;
using RestfulAPI.Models;
using RestfulAPI.Models.Data_Manager;
using RestfulAPI.Models.Entities;
using RestfulAPI.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(
    option => option.UseSqlServer(builder.Configuration.GetConnectionString("default"))
);

//Registering the DataManagers
builder.Services.AddScoped<IDataRepository<Product>, ProductDataManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
