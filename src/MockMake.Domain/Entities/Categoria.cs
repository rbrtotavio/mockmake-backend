using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockMake.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public bool Ativa { get; set; } = true;

        // Propriedade de Navegação
        public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    }
}