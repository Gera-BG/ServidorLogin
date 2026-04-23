using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// TODOS los servicios se agregan ANTES de Build()
// ==========================================

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // o AddSwaggerGen()

// Configuración JWT
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// ✅ Agrega CORS aquí, ANTES de Build()
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWPF", policy =>
    {
        // Quita los espacios en blanco de la URL
        policy.WithOrigins("https://localhost:5001")  // Puerto del cliente si es diferente
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ==========================================
// Construir la aplicación
// ==========================================
var app = builder.Build();

// ==========================================
// Configurar el pipeline (app.Use...)
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // O app.UseSwagger(); app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Aplica CORS antes de autenticación/authorization
app.UseCors("AllowWPF");

app.UseAuthentication();
app.UseAuthorization();  // Solo una vez, no dos

app.MapControllers();

app.Run();
