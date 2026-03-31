using Microsoft.EntityFrameworkCore;
using OutboxPOC.Data;
using OutboxPOC.Interface;
using OutboxPOC.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<EventPublisher, EventPublisher>();
builder.Services.AddHostedService<OutboxProcessor>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "OutboxPOC API V1");
    // Serve the Swagger UI at application root (/)
    c.RoutePrefix = string.Empty;
});

app.MapControllers();

app.Run();