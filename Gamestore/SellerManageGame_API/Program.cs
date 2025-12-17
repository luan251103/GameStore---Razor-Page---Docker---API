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

//Khai Báo DAO
builder.Services.AddScoped<SellerDAO>();

//Khai Báo Repository
builder.Services.AddScoped<ISellerRepository, SellerRepository>();

//Khai Báo Service
builder.Services.AddScoped<ISellerService, SellerService>();

var app = builder.Build();


    app.UseSwagger();
    app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
