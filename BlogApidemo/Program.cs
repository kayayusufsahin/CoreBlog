using BlogApidemo.dataAccsesslayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<context>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("ApiConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Veritabanını oluştur / migration'ları uygula
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<context>().Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
