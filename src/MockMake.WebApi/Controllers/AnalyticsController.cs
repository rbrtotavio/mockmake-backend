using System.Text.Json;
using MockMake.Domain.Entities;
using MockMake.Infrastructure.Data;
using MockMake.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MockMake.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AnalyticsController> _logger;

    public AnalyticsController(AppDbContext context, ILogger<AnalyticsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Registra a intenção de compra/checkout direcionada para o WhatsApp de uma filial.
    /// </summary>
    [HttpPost("checkout")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RegistrarCheckout([FromBody] RegistrarCheckoutDto dto)
    {
        // 1. Valida se a filial de destino existe e está ativa
        var filialExiste = await _context.Filiais
            .AsNoTracking()
            .AnyAsync(f => f.Id == dto.FilialId && f.Ativa);

        if (!filialExiste)
        {
            return NotFound(new { mensagem = "Filial informada não existe ou está inativa." });
        }

        // 2. Calcula métricas derivadas
        int totalItensFisicos = dto.Itens.Sum(i => i.Quantidade);
        string payloadJson = JsonSerializer.Serialize(dto.Itens);

        // 3. Cria a entidade para persistência como JSONB
        var registro = new RegistroVenda
        {
            FilialId = dto.FilialId,
            ValorTotalEstimado = dto.ValorTotalEstimado,
            QuantidadedeItens = totalItensFisicos,
            DetalhesCarrinhoJson = payloadJson,
            CriadoEm = DateTime.UtcNow
        };

        _context.RegistroVendas.Add(registro);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Conversão registrada: Checkout Filial {FilialId} - Total R$ {Valor} ({Itens} itens). ID: {Id}",
            dto.FilialId, dto.ValorTotalEstimado, totalItensFisicos, registro.Id);

        return StatusCode(StatusCodes.Status201Created, new
        {
            mensagem = "Evento de checkout registrado com sucesso.",
            registroId = registro.Id
        });
    }
}