# Camada ORM - Sistema de Vendas

Esta camada implementa a persistência de dados para o sistema de vendas da empresa 123Vendas, seguindo os princípios de Clean Architecture e Domain-Driven Design.

## Estrutura da Camada

### Contexto de Banco de Dados
- **DefaultContext**: Contexto principal do Entity Framework Core
- Configurado para usar banco em memória para desenvolvimento
- Suporte para PostgreSQL em produção
- Mapeamentos de entidades com relacionamentos e constraints

### Repositórios
- **UserRepository**: Operações CRUD para usuários
- **SaleRepository**: Operações CRUD para vendas com consultas avançadas
- **SaleItemRepository**: Operações específicas para itens de venda
- **UnitOfWork**: Padrão para gerenciar transações

### Serviços de Domínio
- **SaleDiscountService**: Aplica regras de desconto por quantidade
- **SaleService**: Coordena operações de negócio para vendas
- **SaleEventService**: Registra eventos de vendas usando Serilog

### Seed Data
- **SeedDataService**: Popula o banco com dados de teste
- Inclui usuários, vendas e itens para demonstração

## Regras de Negócio Implementadas

### Descontos por Quantidade
- **< 4 itens**: Sem desconto
- **4-9 itens**: 10% de desconto
- **10-20 itens**: 20% de desconto
- **> 20 itens**: Não permitido (validação)

### Status de Vendas
- **Pending**: Aguardando aprovação
- **Approved**: Aprovada
- **Completed**: Finalizada
- **Cancelled**: Cancelada
- **Refunded**: Reembolsada

## Configuração

### Desenvolvimento (Banco em Memória)
```csharp
services.AddDbContext<DefaultContext>(options =>
{
    options.UseInMemoryDatabase("SalesDatabase");
});
```

### Produção (PostgreSQL)
```csharp
services.AddDbContext<DefaultContext>(options =>
{
    var connectionString = configuration.GetConnectionString("DefaultConnection");
    options.UseNpgsql(connectionString);
});
```

## Uso

### Registro de Serviços
```csharp
// No Program.cs ou Startup.cs
services.AddOrmServices(configuration);

// Para popular o banco com dados de teste
await serviceProvider.SeedDatabaseAsync();
```

### Exemplo de Uso do Serviço de Vendas
```csharp
public class SalesController : ControllerBase
{
    private readonly ISaleService _saleService;
    
    public SalesController(ISaleService saleService)
    {
        _saleService = saleService;
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleRequest request)
    {
        var sale = new Sale
        {
            CustomerId = request.CustomerId,
            SalesRepId = request.SalesRepId,
            PaymentMethod = request.PaymentMethod,
            Items = request.Items.Select(i => new SaleItem
            {
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList()
        };
        
        var createdSale = await _saleService.CreateSaleAsync(sale);
        return Ok(createdSale);
    }
}
```

## Eventos Implementados

O sistema registra os seguintes eventos usando Serilog:
- **CompraCriada**: Quando uma nova venda é criada
- **CompraAlterada**: Quando uma venda é modificada
- **CompraCancelada**: Quando uma venda é cancelada
- **ItemCancelado**: Quando um item específico é cancelado

## Validações

- Validação de entidades usando FluentValidation
- Validação de regras de negócio no domínio
- Validação de relacionamentos e constraints no banco

## Testes

A camada está preparada para testes unitários e de integração:
- Repositórios podem ser mockados para testes unitários
- Banco em memória facilita testes de integração
- Serviços de domínio são testáveis independentemente

## Próximos Passos

1. Implementar testes unitários para os serviços
2. Implementar testes de integração usando TestContainers
3. Adicionar logging estruturado mais detalhado
4. Implementar cache para consultas frequentes
5. Adicionar auditoria de mudanças
