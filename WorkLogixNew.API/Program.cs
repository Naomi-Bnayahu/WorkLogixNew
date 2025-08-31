//using Microsoft.EntityFrameworkCore;
//using WorkLogixNew.Core.Interfaces.Repositories;
//using WorkLogixNew.Core.Interfaces.Services;
//using WorkLogixNew.Data;
//using WorkLogixNew.Data.Repositories;
//using WorkLogixNew.Service.Services;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddScoped<IDetailRepository, DetailRepository>();
//builder.Services.AddScoped<IDetailService, DetailService>();

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();
//app.UseAuthorization();

//app.MapControllers();
//app.Run();

using Microsoft.EntityFrameworkCore;
using WorkLogixNew.Core.Interfaces.Repositories;
using WorkLogixNew.Core.Interfaces.Services;
using WorkLogixNew.Data;
using WorkLogixNew.Data.Repositories;
using WorkLogixNew.Service.Services;
var builder = WebApplication.CreateBuilder(args);
// === DB ===
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// === DI ===
builder.Services.AddScoped<IDetailRepository, DetailRepository>();
builder.Services.AddScoped<IDetailService, DetailService>();
// === CORS ===
const string ClientCors = "ClientCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(ClientCors, policy =>
        policy.WithOrigins(
                "http://localhost:4200"   // Angular dev server
                                          // הוסף כאן מקורות נוספים אם צריך
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
        // צריך רק אם עובדים עם Cookies/Authorization חוצה-דומיינים:
        //.AllowCredentials()
        );
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
// *** חשוב: להפעיל CORS לפני MapControllers/Authorization ***
app.UseCors(ClientCors);
// אם יש Authentication:
// app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();







