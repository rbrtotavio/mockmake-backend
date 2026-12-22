using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockMake.Domain.Entities
{
    public class RegistroVenda
    {
        public long Id { get; set; }

        public int FilialId { get; set; }
        public Filial Filial { get; set; } = null!;

        public decimal ValorTotalEstimado { get; set; }
        public int QuantidadedeItens { get; set; }

        public string DetalhesCarrinhoJson { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    }
}