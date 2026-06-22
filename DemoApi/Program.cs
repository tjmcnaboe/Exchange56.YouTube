using Exchange56.YouTube.Common.Interfaces;
using Exchange56.YouTube.Core;
using Exchange56.YouTube.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddApplicationPart(typeof(Exchange56.YouTube.Endpoints.Controllers.PlaylistsController).Assembly);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add CORS to allow WASM client from https://localhost:7264
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWasm", policy =>
    {
        policy.WithOrigins("https://localhost:7264")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Register YouTube services from Exchange56.YouTube.Core
// This includes DbContext, repositories, and services
builder.Services.AddYouTubeServices(builder.Configuration);

// Register the partition key resolver (required for database operations)
builder.Services.AddYouTubePartitionKeyResolver();

// Register read-only service interfaces that wrap the full implementations
// IVideoService already implements the read-only methods
builder.Services.AddScoped<IVideoServiceReadOnly>(sp => 
    sp.GetRequiredService<IVideoService>() as IVideoServiceReadOnly 
    ?? throw new InvalidOperationException("IVideoService does not implement IVideoServiceReadOnly"));

// IPlaylistService already implements the read-only methods (via IPlaylistReaderService)
builder.Services.AddScoped<IPlaylistServiceReadOnly>(sp => 
    sp.GetRequiredService<IPlaylistService>() as IPlaylistServiceReadOnly 
    ?? throw new InvalidOperationException("IPlaylistService does not implement IPlaylistServiceReadOnly"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Use CORS policy
app.UseCors("AllowWasm");

app.UseAuthorization();

app.MapControllers();

app.Run();
