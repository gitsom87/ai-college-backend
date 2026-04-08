using ai_college_backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();   //REQUIRED
builder.Services.AddSwaggerGen();             // Swagger

builder.Services.AddHttpClient();             // (for ML later)

// FIX HERE
builder.Services.AddHttpClient<MLService>();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();

