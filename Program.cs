using Microsoft.EntityFrameworkCore;
using StudentWebApi.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StudentDb")));

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();