using MockMake.Infrastructure.Data;
using MockMake.WebApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MockMake.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FiliaisController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FiliaisController(AppDbContext context)
        {
            _context = context;
        }

        ///<summary>
        /// Retorna a lista de todas as filiais ativas pra seleção no front-end.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<FilialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ObterFiliaisAtivas()
        {
            var filiais = await _context.Filiais
                .AsNoTracking()
                .Where(f => f.Ativa)
                .OrderBy(f => f.Nome)
                .Select(f => new FilialDto
                {
                    Id = f.Id,
                    Nome = f.Nome,
                    NumeroWhatsapp = f.NumeroWhatsapp
                })
                .ToListAsync();
            
            return Ok(filiais);
        }
    }
}