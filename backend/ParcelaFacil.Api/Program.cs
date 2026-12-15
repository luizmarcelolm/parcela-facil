// Lê o arquivo .env (procurando também nas pastas acima) e joga cada linha
// nas variáveis de ambiente. Assim DATABASE_URL e FRONTEND_URL ficam disponíveis
// via Environment.GetEnvironmentVariable(...) sem estarem escritas no código.
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Registra os controllers (classes da pasta Controllers).
builder.Services.AddControllers();

var app = builder.Build();

// Liga as rotas definidas nos controllers (ex.: GET /api/health).
app.MapControllers();

app.Run();
