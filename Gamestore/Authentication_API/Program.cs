using BussinessLogic.Interfaces;
using BussinessLogic.Services;
using DataAccess.DAOs;
using Repository.Interfaces;
using Repository.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<AuthenticationDAO>();
builder.Services.AddScoped<SendEmail>();
builder.Services.AddScoped<RandomCode>();




//Khai Báo Repository
builder.Services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();


//Khai Báo Service
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
