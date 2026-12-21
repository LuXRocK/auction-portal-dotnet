using Auctions.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Auctions.Api.Configuration;
using Auctions.Api.Services;
using Auctions.Api.Domain;
using Microsoft.AspNetCore.Identity;
using Auctions.Api.Hubs;
using Auctions.Api.BackgroundJobs;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<AuctionSettings>(
    builder.Configuration.GetSection(AuctionSettings.SectionName));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection(EmailSettings.SectionName));

builder.Services.Configure<FileStorageSettings>(
    builder.Configuration.GetSection(FileStorageSettings.SectionName));

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.AddScoped<AuctionService>();

builder.Services.AddScoped<AuctionImageService>();

builder.Services.AddScoped<AuctionClosingService>();

builder.Services.AddProblemDetails();

builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
?? [])
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddAuthorization();

builder.Services.AddSignalR();

builder.Services.AddSingleton<IAuctionNotifier, SignalRAuctionNotifier>();

builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();

builder.Services.AddSingleton<IFileStorage, LocalFileStorage>();

builder.Services.AddHostedService<AuctionClosingWorker>();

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

app.UseCors();

var uploadsPath = Path.Combine(
    app.Environment.ContentRootPath,
    app.Services.GetRequiredService<IOptions<FileStorageSettings>>().Value.RootPath);
Directory.CreateDirectory(uploadsPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

app.UseAuthentication();

app.UseAuthorization();

app.MapGroup("api/auth").MapIdentityApi<ApplicationUser>().WithTags("Auth");
app.MapHub<AuctionHub>("/hubs/auctions");

app.MapControllers();

app.Run();
