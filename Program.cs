using projectbackend.Data;
using projectbackend.Services;
using Microsoft.EntityFrameworkCore;
using projectbackend.ML;

var builder = WebApplication.CreateBuilder(args);

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("http://gradpredictapp.runasp.net") // your frontend origin
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Configure EF Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register custom services
builder.Services.AddScoped<GpaService>();

// Add controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Train and save the ML model at startup
var trainer = new Trainer();
trainer.Train("ML/training-data.csv", "Models/model.zip");

Console.WriteLine("✅ Model trained and saved to Models/model.zip");

var app = builder.Build();

// Middleware pipeline
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GradPredict API v1");
    c.RoutePrefix = string.Empty; // <-- makes Swagger UI load at "/"
});

// Use CORS
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
