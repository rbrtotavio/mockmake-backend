namespace MockMake.Domain.Contracts
{
    public interface IErpClient
    {
        /// <summary>
        /// Consulta os saldos atuais de estoque diretamente na origem do ERP.
        /// </summary>
        Task<IEnumerable<ItemEstoqueErpDto>> ObterSaldosEstoqueAsync(CancellationToken cancellationToken);
    }
}