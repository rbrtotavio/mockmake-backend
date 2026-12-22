using MockMake.Domain.Contracts;
using MockMake.Domain.Entities;
using MockMake.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MockMake.Infrastructure.Services;

public class ErpSyncWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ErpSyncWorker> _logger;
    private static readonly TimeSpan IntervaloSync = TimeSpan.FromMinutes(5);

    public ErpSyncWorker(IServiceProvider serviceProvider, ILogger<ErpSyncWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ErpSyncWorker iniciado com ciclo de {Minutos} minutos.", IntervaloSync.TotalMinutes);

        // PeriodicTimer oferece timing preciso sem drift acumulativo
        using var timer = new PeriodicTimer(IntervaloSync);

        // Executa uma sincronização imediata na subida da aplicação
        await SincronizarEstoqueAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            await SincronizarEstoqueAsync(stoppingToken);
        }
    }

    private async Task SincronizarEstoqueAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando ciclo de sincronização com o ERP em: {Horario}", DateTime.UtcNow);

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var erpClient = scope.ServiceProvider.GetRequiredService<IErpClient>();

            // 1. Busca os saldos no ERP com resiliência
            var itensErp = await erpClient.ObterSaldosEstoqueAsync(cancellationToken);

            // 2. Carrega mapas de correlação em memória para processamento rápido
            var filiaisMap = await dbContext.Filiais
                .AsNoTracking()
                .Where(f => f.Ativa)
                .ToDictionaryAsync(f => f.CodigoErp, f => f.Id, cancellationToken);

            var produtosMap = await dbContext.Produtos
                .AsNoTracking()
                .ToDictionaryAsync(p => p.Sku, p => p.Id, cancellationToken);

            // 3. Carrega o estado atual dos estoques para decidir entre Insert ou Update (Upsert)
            var estoquesAtuais = await dbContext.Estoques
                .ToListAsync(cancellationToken);

            var agora = DateTime.UtcNow;
            int processados = 0;

            foreach (var item in itensErp)
            {
                if (!filiaisMap.TryGetValue(item.CodigoFilialErp, out var filialId))
                    continue;

                if (!produtosMap.TryGetValue(item.Sku, out var produtoId))
                    continue;

                // REGRA DE NEGÓCIO: Saldo negativo do ERP é normalizado para 0
                int saldoNormalizado = item.SaldoFisico < 0 ? 0 : item.SaldoFisico;

                var estoqueExistente = estoquesAtuais
                    .FirstOrDefault(e => e.FilialId == filialId && e.ProdutoId == produtoId);

                if (estoqueExistente != null)
                {
                    estoqueExistente.Quantidade = saldoNormalizado;
                    estoqueExistente.UltimaSincronizacao = agora;
                }
                else
                {
                    var novoEstoque = new EstoqueFilial
                    {
                        FilialId = filialId,
                        ProdutoId = produtoId,
                        Quantidade = saldoNormalizado,
                        UltimaSincronizacao = agora
                    };
                    dbContext.Estoques.Add(novoEstoque);
                }

                processados++;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Sincronização concluída com sucesso. Itens processados/atualizados: {Total}", processados);
        }
        catch (Exception ex)
        {
            // Resiliência mandatória: Falha no ERP NÃO derruba a Web API
            _logger.LogError(ex, "Erro ao sincronizar dados com o ERP. A vitrine continuará operando com o último estado salvo.");
        }
    }
}