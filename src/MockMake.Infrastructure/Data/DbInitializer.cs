using System.Linq.Expressions;
using MockMake.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MockMake.Infrastructure.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            //se já existirem filiais cadastradas, encerra para evitar duplicidade
            if (await context.Filiais.AnyAsync())
            {
                return;
            }

            // 1. Cadastra as filiais de teste
            var filialCentro = new Filial
            {
                Nome = "Filial Centro",
                CodigoErp = "FIL-01",
                NumeroWhatsapp = "5500900000001",
                Ativa = true
            };

            var filialShopping = new Filial
            {
                Nome = "Filial Shopping",
                CodigoErp = "FIL-02",
                NumeroWhatsapp = "5500900000002",
                Ativa = true
            };

            await context.Filiais.AddRangeAsync(filialCentro, filialShopping);

            // 2. Cadastra categorias base
            var catLabios = new Categoria { Nome = "Batom e Lábios", Slug = "batom-e-labios", Ativa = true };
            var catOlhos = new Categoria { Nome = "Olhos e Sobrancelhas", Slug = "olhos-e-sobrancelhas", Ativa = true };
            var catPele = new Categoria { Nome = "Cuidados com a Pele", Slug = "cuidados-com-a-pele", Ativa = true };

            await context.Categorias.AddRangeAsync(catLabios, catOlhos, catPele);

            // 3. Cadastra produtos no catálogo
            var batomMatte = new Produto
            {
                Sku = "7891000111",
                Nome = "Batom Líquido Matte Rosa Encanto",
                Descricao = "Alta pigmentação e fixação prolongada por até 12h.",
                ImagemUrl = "https://placehold.co/400x400/e91e63/ffffff?text=Batom+Rosa",
                PrecoBase = 29.90m,
                PrecoPromocional = 19.90m,
                AtivoNoSite = true,
                Categoria = catLabios
            };

            var rimelVolume = new Produto
            {
              Sku = "7891000222",
              Nome = "Máscara de Cílios Volume Extremo",
              Descricao = "Efeito cílios postiços resistente à água.",
              ImagemUrl = "https://placehold.co/400x400/212121/ffffff?text=Mascara+Cilios",
              PrecoBase = 35.00m,
              PrecoPromocional = null,
              AtivoNoSite = true,
              Categoria = catOlhos
            };

            var serumFacial = new Produto
            {
              Sku = "7891000333",
              Nome = "Sérum Facial Vitamina C 30ml",
              Descricao = "Ação clareadora, antioxidante e anti-idade.",
              ImagemUrl = "https://placehold.co/400x400/ff9800/ffffff?text=Serum+Vit+C",
              PrecoBase = 59.90m,
              PrecoPromocional = 49.90m,
              AtivoNoSite = true,
              Categoria = catPele
            };

            await context.Produtos.AddRangeAsync(batomMatte, rimelVolume, serumFacial);

            // 4. Cadastra estoques distintos por filial para testar a vitrine
            // Cenário de teste:
            // - Filial Centro tem Batom (15) e Sérum (8). Máscara com 0 (não deve aparecer).
            // - Filial Shopping tem Máscara (10) e Sérum (5). Batom sem registro (não deve aparecer).

            var estoques = new List<EstoqueFilial>
            {
                new() { Filial = filialCentro, Produto = batomMatte, Quantidade = 15 },
                new() { Filial = filialCentro, Produto = rimelVolume, Quantidade = 0 }, // Não deve vir na vitrine do Centro
                new() { Filial = filialCentro, Produto = serumFacial, Quantidade = 8 },

                new() { Filial = filialShopping, Produto = rimelVolume, Quantidade = 10 },
                new() { Filial = filialShopping, Produto = serumFacial, Quantidade = 5 }
            };

            await context.Estoques.AddRangeAsync(estoques);

            await context.SaveChangesAsync();
        }
    }
}