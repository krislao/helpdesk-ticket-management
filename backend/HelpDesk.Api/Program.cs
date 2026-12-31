using HelpDesk.Api.Middleware;
using HelpDesk.Application.Interfaces;
using HelpDesk.Application.Services;
using HelpDesk.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod();
    });
});
builder.Services.AddScoped<ITicketService, TicketService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
                .GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Database connection string is missing.");
builder.Services.AddDbContext<HelpDeskDbContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactFrontend");

app.UseRequestTrackingMiddleware();

app.UseAuthorization();

app.MapControllers();


// health check endpoint
app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        status = "Healthy",
        application = "HelpDesk API",
        timestamp = DateTime.UtcNow
    });
});

//database connectivity check endpoint
app.MapGet("/api/diagnostics/database", async (HelpDeskDbContext dbContext) =>
{
    bool canConnect = await dbContext.Database.CanConnectAsync();
    var categories = await dbContext.TicketCategories
                        .AsNoTracking()
                        .OrderBy(c => c.Name)
                        .Select(c => new { c.Id, c.Name })
                        .ToListAsync();

    return Results.Ok(new
    {
        DatabaseConnected = canConnect,
        CategoryCount = categories.Count,
        Categories = categories
    });
});

//Retrieve all categories
app.MapGet("/api/categories", async (HelpDeskDbContext dbContext) =>
{
    var categories = await dbContext.TicketCategories
                        .AsNoTracking()
                        .OrderBy(c => c.Name)
                        .ToListAsync();

    return Results.Ok(categories);
});

//Retrieve category by ID
app.MapGet("/api/categories/{categoryId:guid}", async (Guid categoryId, HelpDeskDbContext dbContext) =>
{
    var category = await dbContext.TicketCategories.FirstOrDefaultAsync(c => c.Id == categoryId);

    return Results.Ok(category);
});

app.Run();
