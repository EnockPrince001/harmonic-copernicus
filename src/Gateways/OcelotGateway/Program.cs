using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add Ocelot configuration from ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Add Ocelot services
builder.Services.AddOcelot();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("X-Service-Name", "X-Service-Port", "X-Gateway-Name");
    });
});

// Configure Kestrel to listen on port 5001
builder.WebHost.UseUrls("http://localhost:5001");

var app = builder.Build();

app.UseCors("AllowAll");

// Add custom middleware to add gateway identification header
app.Use(async (context, next) =>
{
    // Skip for the health endpoint
    if (context.Request.Path.StartsWithSegments("/health"))
    {
        await next();
        return;
    }
    
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Gateway-Name"] = "Ocelot";
        context.Response.Headers["X-Gateway-Port"] = "5001";
        return Task.CompletedTask;
    });
    await next();
});

// Health check endpoint (before Ocelot middleware)
app.MapGet("/health", () => new { 
    gateway = "Ocelot", 
    status = "healthy", 
    timestamp = DateTime.UtcNow,
    port = 5001,
    features = new[] { "Easy Configuration", "Rate Limiting", "Request Aggregation", "Built-in JWT" }
});

// Use Ocelot middleware
await app.UseOcelot();

app.Run();
