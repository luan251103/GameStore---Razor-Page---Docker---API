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

//Bắt Đầu Khai Báo

//Khai Báo DAO
builder.Services.AddScoped<MoneyManagementDAO>();
builder.Services.AddScoped<CheckProfileGameDAO>();

//Khai Báo Repository
builder.Services.AddScoped<IMoneyManagementRepository, MoneyManagementRepository>();
builder.Services.AddScoped<ICheckProfileGameRepository, CheckprofileGameRepository>();

//Khai Báo Service
builder.Services.AddScoped<IMoneyManagementService, MoneyManagementService>();
builder.Services.AddScoped<ICheckProfileGameService, CheckProfileGameService>();

//Kết Thúc Khai Báo

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
