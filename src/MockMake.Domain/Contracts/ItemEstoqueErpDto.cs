namespace MockMake.Domain.Contracts
{
    public class ItemEstoqueErpDto
    {
        public string CodigoFilialErp { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int SaldoFisico { get; set; }
    }
}