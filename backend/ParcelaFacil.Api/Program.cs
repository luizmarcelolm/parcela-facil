using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Repositories;
using ParcelaFacil.Api.Services;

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

// Repositories e Services: "Scoped" = uma instância nova por requisição,
// igual ao AppDbContext que eles usam.
builder.Services.AddScoped<CursoRepository>();
builder.Services.AddScoped<AlunoRepository>();
builder.Services.AddScoped<CompraRepository>();
builder.Services.AddScoped<CursoService>();
builder.Services.AddScoped<AlunoService>();
builder.Services.AddScoped<CompraService>();

// Registra os controllers (classes da pasta Controllers).
builder.Services.AddControllers();

var app = builder.Build();

// Popula o banco com os dados iniciais (só se a tabela de cursos estiver vazia).
// O AppDbContext é "scoped" (um por requisição), então criamos um escopo só para o seed.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    Seed.Executar(db);
}

// Serve os arquivos da pasta wwwroot (ex.: /cursos/excel.svg, as imagens dos cursos).
app.UseStaticFiles();

// Liga as rotas definidas nos controllers (ex.: GET /api/health).
app.MapControllers();

app.Run();
