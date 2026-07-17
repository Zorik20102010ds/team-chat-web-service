using Microsoft.EntityFrameworkCore;
using TeamChat.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TeamChat API",
        Version = "v1",
        Description = "Educational team chat web service built with ASP.NET Core, EF Core and SQLite."
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
                      ?? "Data Source=teamchat.db"));

var app = builder.Build();

// The SQLite database is created automatically on first start,
// so the project runs out of the box without manual migrations.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();

// Serve the browser client from wwwroot (index.html at "/").
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
