using Infrastructure.Conttext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<FDADbContext>
    (options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"))
    );

var app = builder.Build();



app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
