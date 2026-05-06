using Microsoft.EntityFrameworkCore;
using OrderFlow.API.Data;

var builder = WebApplication.CreateBuilder(args);

// ESTA LINHA ABAIXO RESOLVE O SEU ERRO:
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=OrderFlow.db"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
