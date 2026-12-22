# mockMake API

Protótipo de API para a vitrine online de uma loja com várias filiais. O cliente escolhe a filial, vê os produtos com estoque nela e finaliza o pedido pelo WhatsApp. A API fornece as filiais e o catálogo, sincroniza o estoque com um ERP (simulado) e registra os checkouts.

O frontend fica em um repositório separado, `mockmake-webapp`.

## Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 com Npgsql
- PostgreSQL
- Swagger (Swashbuckle)

## Estrutura

```
MockMake.slnx
src/
  MockMake.Domain/          entidades e contrato do cliente de ERP
  MockMake.Infrastructure/  DbContext, migrations, seed, mock do ERP e worker de sincronização
  MockMake.WebApi/          controllers, DTOs e configuração da aplicação
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/filiais` | Lista as filiais ativas, com o número de WhatsApp |
| GET | `/api/produtos?filialId=1` | Lista os produtos disponíveis na filial. Aceita `categoriaSlug` como filtro opcional |
| POST | `/api/analytics/checkout` | Registra um checkout direcionado para o WhatsApp da filial |

Há exemplos de requisição em `src/MockMake.WebApi/MockMake.WebApi.http`.

## Regras de negócio

- Só aparecem na vitrine produtos ativos no site e com estoque maior que zero na filial selecionada.
- Filial inexistente ou inativa retorna 404, tanto na listagem de produtos quanto no checkout.
- O preço promocional só vale como preço final se for maior que zero e menor que o preço base.
- O estoque é sincronizado com o ERP quando a aplicação sobe e depois a cada 5 minutos.
- Saldo negativo vindo do ERP é gravado como zero.
- Itens do ERP com filial (inativa ou não cadastrada) ou SKU desconhecido são ignorados.
- Se a sincronização falhar, o erro vai para o log e a API continua com o último estoque salvo.
- O checkout exige ao menos um item, quantidade mínima de 1 e valores maiores que zero. Os itens do carrinho são gravados em uma coluna `jsonb`.
- O checkout não baixa estoque nem envia mensagem; apenas registra a intenção de compra.

## Como rodar

Requisitos: SDK do .NET 8 ou superior com o runtime do ASP.NET Core 8, uma instância do PostgreSQL e a ferramenta `dotnet-ef` (`dotnet tool install --global dotnet-ef`). O arquivo `.slnx` exige o SDK 9.0.200 ou mais recente; com o SDK 8, use os projetos diretamente, como nos comandos abaixo.

Na raiz do repositório:

1. Configure a connection string com user-secrets:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=mockmake;Username=postgres;Password=SUA_SENHA" --project src/MockMake.WebApi
   ```

2. Aplique as migrations. Isso precisa ser feito antes da primeira execução, porque a aplicação insere os dados iniciais ao subir, mas não cria as tabelas:

   ```bash
   dotnet ef database update --project src/MockMake.Infrastructure --startup-project src/MockMake.WebApi
   ```

3. Suba a API:

   ```bash
   dotnet run --project src/MockMake.WebApi --launch-profile http
   ```

A API responde em `http://localhost:5106` e o Swagger fica em `http://localhost:5106/swagger`.

Na primeira execução são criadas duas filiais, três categorias e três produtos de exemplo. Os números de WhatsApp são fictícios. Logo em seguida a sincronização substitui parte do estoque inicial pelos saldos do mock.

## Limitações atuais

- O ERP é um mock com saldos fixos (`ErpClientMock`). Uma integração real precisa implementar `IErpClient`.
- Não há autenticação nem autorização.
- Não há testes automatizados.
- O valor total do checkout é informado por quem chama a API e não é recalculado no servidor.
- O frontend ainda não está integrado à API.
