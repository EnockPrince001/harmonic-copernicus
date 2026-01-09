var builder = WebApplication.CreateBuilder(args);

// Add YARP reverse proxy services
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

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

// Configure Kestrel to listen on port 5000
builder.WebHost.UseUrls("http://localhost:5000");

var app = builder.Build();

app.UseCors("AllowAll");

// Add custom middleware to add gateway identification header
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Gateway-Name"] = "YARP";
        context.Response.Headers["X-Gateway-Port"] = "5000";
        return Task.CompletedTask;
    });
    await next();
});

// Map YARP reverse proxy
app.MapReverseProxy();

// Health check endpoint
app.MapGet("/health", () => new { 
    gateway = "YARP", 
    status = "healthy", 
    timestamp = DateTime.UtcNow,
    port = 5000,
    features = new[] { "High Performance", "Native .NET", "Request Transforms", "Load Balancing" }
});

app.Run();
