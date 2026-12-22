using System.ComponentModel.DataAnnotations;

namespace MockMake.WebApi.DTOs;

public class ItemCarrinhoDto
{
    [Required]
    public string Sku { get; set; } = string.Empty;

    [Required]
    public string Nome { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O preço unitário deve ser maior que zero.")]
    public decimal PrecoUnitario { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A quantidade deve ser de pelo menos 1 item.")]
    public int Quantidade { get; set; }
}

public class RegistrarCheckoutDto
{
    [Range(1, int.MaxValue, ErrorMessage = "FilialId inválido.")]
    public int FilialId { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor total estimado deve ser maior que zero.")]
    public decimal ValorTotalEstimado { get; set; }

    [MinLength(1, ErrorMessage = "O carrinho deve conter pelo menos 1 item.")]
    public List<ItemCarrinhoDto> Itens { get; set; } = new();
}