using RiskScoringService.Services;

var builder = WebApplication.CreateBuilder(args);

// ✅ Register controller services
builder.Services.AddControllers();

// ✅ Register your custom service
builder.Services.AddSingleton<RiskScoreService>();

// ✅ Add Swagger support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(8085); // Bind to port 8087
});

var app = builder.Build();

// ✅ Enable Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// ✅ Map controller routes
app.MapControllers();

app.Run();
