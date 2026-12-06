// Configure the host, app settings, logging, and dependency injection container
var builder = WebApplication.CreateBuilder(args);

// Registers MVC services to handle controller actions
builder.Services.AddControllers();

// Compiles the configuration and registered services into a runnable WebApplication instance
var app = builder.Build();

// Configure middleware
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Starts web server to listen to HTTP requests
app.Run();
