using Microsoft.EntityFrameworkCore;
using PesquisaApp.Domain.Repositories;
using PesquisaApp.Domain.Shared;
using PesquisaApp.Infrastructure.Persistence;
using PesquisaApp.Infrastructure.Repositories;
//using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<PesquisaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Default"),
        b => b.MigrationsAssembly("PesquisaApp.Infrastructure")
    )
);

// Repositories
builder.Services.AddScoped<IPesquisaRepository, PesquisaRepository>();

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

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