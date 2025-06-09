using pbl3;
using System.Text.Json.Serialization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

string? mode = Environment.GetEnvironmentVariable("HR_DB_MODE");
if (mode == "seed") {
    ToLam db = new ToLam();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    Seed.Database(db);

    Console.WriteLine("Seeded database. Now run without HR_DB_MODE");
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ToLam>();
builder.Services.AddScoped<pbl3.Services.FineCalculatorService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", option =>
{
    option.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer = true,
        ValidIssuer = "HOURIN",
        ValidateAudience = true,
        ValidAudience = "pbl3",
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("pbl3-jwt-key-miyu-saki-miyako-moe")
        ),
        ValidateLifetime = true,
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();

app.Run();

