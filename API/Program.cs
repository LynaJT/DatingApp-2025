using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. Test "Git Pull" from Branch feature/testPR

builder.Services.AddControllers();	//Different Things
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
  
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();

app.Run();
