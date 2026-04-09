using ai_college_backend.Services;
using ai_college_backend.Services.College;
using ai_college_backend.Services.Interfaces;
using ai_college_backend.Services.ML;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();
builder.Services.AddHttpClient<IMLService, MLService>();
builder.Services.AddScoped<IRankService, RankService>();

var app = builder.Build();

// VERY IMPORTANT ORDER
app.UseCors("AllowAll");   // must be BEFORE MapControllers

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();