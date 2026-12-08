using Auctions.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Auctions.Api.Configuration;
using Auctions.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<AuctionSettings>(
    builder.Configuration.GetSection(AuctionSettings.SectionName));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<AuctionService>();

builder.Services.AddProblemDetails();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
