using MockMake.Domain.Contracts;
using MockMake.Infrastructure.Data;
using MockMake.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Recupera a connection string (busca primeiro nos user-secrets, depois no appsettings / variáveis de ambiente)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("A ConnectionString 'DefaultConnection' não foi configurada.");

// 2. Registra o AppDbContext no contêiner de injeção de dependência com PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsqlOptions =>
    {
        // Define onde os arquivos de migração (migrations) serão gerados fisicamente
        npgsqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
        
        // Resiliência de conexão para bancos em nuvem (reconecta caso a internet oscile)
        npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorCodesToAdd: null);
    });
});

// Configuração de CORS para permitir Vite local e Vercel
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontEnd", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "https://*.vercel.app" // Cobre os deploys de preview da Vercel
            )
            .SetIsOriginAllowedToAllowWildcardSubdomains()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Registra o cliente do ERP (mock atual; substitui pela implementação HTTP/DB real depois)
builder.Services.AddScoped<IErpClient, ErpClientMock>();

// Registra o serviço de background para sincronização periódica
builder.Services.AddHostedService<ErpSyncWorker>();

// 3. Adiciona controllers e documentação Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. Configuração do pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontEnd");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbInitializer.SeedAsync(dbContext);
}

app.Run();