namespace MockMake.WebApi.DTOs
{
    public class ProdutoVitrineDto
    {
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string? ImagemUrl { get; set; }
        public decimal PrecoBase { get; set; }
        public decimal? PrecoPromocional { get; set; }
        public decimal PrecoFinal => PrecoPromocional.HasValue && PrecoPromocional.Value > 0 && PrecoPromocional.Value < PrecoBase
            ? PrecoPromocional.Value
            : PrecoBase;

        public int QuantidadeDisponivel { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
        public string CategoriaSlug { get; set; } = string.Empty;
    }
}