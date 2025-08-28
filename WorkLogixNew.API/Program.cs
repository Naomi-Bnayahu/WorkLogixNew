using Microsoft.EntityFrameworkCore;
using WorkLogixNew.Core.Interfaces.Repositories;
using WorkLogixNew.Core.Interfaces.Services;
using WorkLogixNew.Data;
using WorkLogixNew.Data.Repositories;
using WorkLogixNew.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDetailRepository, DetailRepository>();
builder.Services.AddScoped<IDetailService, DetailService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.Run();

