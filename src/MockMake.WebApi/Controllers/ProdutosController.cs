using MockMake.Infrastructure.Data;
using MockMake.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MockMake.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        ///<summary>
        /// Retorna catálogo de produtos com estoque positivo para a filial selecionada.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ProdutoVitrineDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ObterProdutosPorFilial(
            [FromQuery] int filialId,
            [FromQuery] string? categoriaSlug = null)
        {
            if (filialId <= 0 )
            {
                return BadRequest(new { mensagem = "O parâmetro 'filialId' é obrigatório e deve ser válido" });
            }

            var filialExiste = await _context.Filiais
                .AsNoTracking()
                .AnyAsync(f => f.Id == filialId && f.Ativa);

            if (!filialExiste)
            {
                return NotFound(new { mensagem = " Filial não encontrada ou inativa" });
            }

            // Consulta combinada: Produto ativo no site + Estoque positivo na filial selecionada
            var query = _context.Estoques
                .AsNoTracking()
                .Where(e => e.FilialId == filialId && e.Quantidade > 0 && e.Produto.AtivoNoSite);

            // Filtro opcional por categoria (se informado na URL)
            if(!string.IsNullOrWhiteSpace(categoriaSlug))
            {
                query = query.Where(e => e.Produto.Categoria.Slug == categoriaSlug.ToLower());
            }

            // Projeção otimizada direta para o DTo (busca apenas as colunas necessárias no PostgreSQL)
            var produtos = await query
                .OrderBy(e => e.Produto.Nome)
                .Select(e => new ProdutoVitrineDto
                {
                    Id = e.Produto.Id,
                    Sku = e.Produto.Sku,
                    Nome = e.Produto.Nome,
                    Descricao = e.Produto.Descricao,
                    ImagemUrl = e.Produto.ImagemUrl,
                    PrecoBase = e.Produto.PrecoBase,
                    PrecoPromocional = e.Produto.PrecoPromocional,
                    QuantidadeDisponivel = e.Quantidade,
                    CategoriaNome = e.Produto.Categoria.Nome,
                    CategoriaSlug = e.Produto.Categoria.Slug
                })
                .ToListAsync();
            
            return Ok(produtos);
        }
    }
}