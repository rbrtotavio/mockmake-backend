namespace MockMake.Domain.Entities
{
    public class Filial
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CodigoErp { get; set; } = string.Empty;
        public string NumeroWhatsapp { get; set; } = string.Empty;
        public bool Ativa { get; set; } = true;
        
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Propriedades de Navegação (EF) Core
        public ICollection<EstoqueFilial> Estoques { get; set; } = new List<EstoqueFilial>();
        public ICollection<RegistroVenda> RegistrosVendas { get; set; } = new List<RegistroVenda>();
    }
}