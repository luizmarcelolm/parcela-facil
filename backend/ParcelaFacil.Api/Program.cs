using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;

// Lê o arquivo .env (procurando também nas pastas acima) e joga cada linha
// nas variáveis de ambiente. Assim DATABASE_URL e FRONTEND_URL ficam disponíveis
// via Environment.GetEnvironmentVariable(...) sem estarem escritas no código.
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// String de conexão do Neon, vinda do .env (ou do painel do Render em produção).
var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? throw new InvalidOperationException("A variável DATABASE_URL não foi definida.");

// Registra o AppDbContext usando PostgreSQL (Npgsql).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Registra os controllers (classes da pasta Controllers).
builder.Services.AddControllers();

var app = builder.Build();

// Liga as rotas definidas nos controllers (ex.: GET /api/health).
app.MapControllers();

app.Run();
