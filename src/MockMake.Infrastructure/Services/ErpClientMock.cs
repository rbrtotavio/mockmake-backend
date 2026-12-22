using MockMake.Domain.Contracts;

namespace MockMake.Infrastructure.Services
{
    public class ErpClientMock : IErpClient
    {
        public Task<IEnumerable<ItemEstoqueErpDto>> ObterSaldosEstoqueAsync(CancellationToken cancellationToken)
        {
            //mock que simula os dados retornados pelo ERP
            var itens = new List<ItemEstoqueErpDto>
            {
                // Saldo atualizado para Filial Centro (FIL-01)
                new() { CodigoFilialErp = "FIL-01", Sku = "7891000111", SaldoFisico = 42 },
                // Saldo negativo proposital: deve ser normalizado para 0 na vitrine
                new() { CodigoFilialErp = "FIL-01", Sku = "7891000222", SaldoFisico = -3 },
                new() { CodigoFilialErp = "FIL-01", Sku = "7891000333", SaldoFisico = 14 },

                // Saldo atualizado para Filial Shopping (FIL-02)
                new() { CodigoFilialErp = "FIL-02", Sku = "7891000111", SaldoFisico = 20 },
                new() { CodigoFilialErp = "FIL-02", Sku = "7891000222", SaldoFisico = 5 }
            };

            return Task.FromResult<IEnumerable<ItemEstoqueErpDto>>(itens);
        }
    }
}