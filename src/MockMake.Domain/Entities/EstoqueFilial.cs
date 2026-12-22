using System;

namespace MockMake.Domain.Entities;

public class EstoqueFilial
{
    public int FilialId { get; set; }
    public Filial Filial { get; set; } = null!;

    public int ProdutoId { get; set; }
    public Produto Produto { get; set; } = null!;

    public int Quantidade { get; set; }
    
    public DateTime UltimaSincronizacao { get; set; } = DateTime.UtcNow;
}