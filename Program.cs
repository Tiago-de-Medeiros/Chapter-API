using ApiLivros.Contexts;
using ApiLivros.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

string conexao = builder.Configuration.GetConnectionString("Chapter") ?? "";
builder.Services.AddDbContext<ChapterContext>(opcoes =>
    opcoes.UseMySQL(conexao));

builder.Services.AddScoped<LivroRepository>();
builder.Services.AddScoped<UsuarioRepository>();

builder.Services.AddAuthentication("JwtBearer")
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("chapter-chave-autenticacao-segura-2026")),
            ClockSkew = TimeSpan.FromMinutes(60),
            ValidIssuer = "ApiLivros",
            ValidAudience = "ApiLivros"
        };
    });

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opcoes =>
        opcoes.SwaggerEndpoint("/openapi/v1.json", "ApiLivros"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();