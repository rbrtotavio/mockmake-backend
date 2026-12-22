using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockMake.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }
        public string? ImagemUrl { get; set; }

        public decimal PrecoBase { get; set; }
        public decimal? PrecoPromocional { get; set; }
        
        public bool AtivoNoSite { get; set; } = true;
        public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        public ICollection<EstoqueFilial> Estoques { get; set; } = new List<EstoqueFilial>();
    }
}