using CVScreeningAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Required for IIS hosting
builder.WebHost.UseIISIntegration();

// ------------------ CORS ------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
// -------------------------------------------

// Add services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register custom services
builder.Services.AddScoped<IDocumentParser, DocumentParser>();
builder.Services.AddScoped<IGroqLlmService, GroqLlmService>();

builder.Services.AddHttpClient<IGroqLlmService, GroqLlmService>();
builder.Services.AddHttpClient();

// ❌ Removed all EF Core / AppDbContext registrations

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Apply CORS
app.UseCors("AllowReactApp");
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();
