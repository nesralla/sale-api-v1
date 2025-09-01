using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;

namespace Ambev.DeveloperEvaluation.ORM;

/// <summary>
/// Service for seeding the database with initial test data
/// </summary>
public class SeedDataService
{
    private readonly IUserRepository _userRepository;
    private readonly ISaleRepository _saleRepository;

    /// <summary>
    /// Initializes a new instance of SeedDataService
    /// </summary>
    /// <param name="userRepository">The user repository</param>
    /// <param name="saleRepository">The sale repository</param>
    public SeedDataService(IUserRepository userRepository, ISaleRepository saleRepository)
    {
        _userRepository = userRepository;
        _saleRepository = saleRepository;
    }

    /// <summary>
    /// Seeds the database with initial test data
    /// </summary>
    /// <returns>A task that represents the seeding operation</returns>
    public async Task SeedAsync()
    {
        // Criar usuários de teste
        var users = await CreateTestUsersAsync();

        // Criar vendas de teste
        await CreateTestSalesAsync(users);
    }

    private async Task<List<User>> CreateTestUsersAsync()
    {
        var users = new List<User>();

        // Criar clientes
        var customer1 = new User
        {
            Username = "joao.silva",
            Email = "joao.silva@email.com",
            FullName = "João Silva",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };
        users.Add(await _userRepository.CreateAsync(customer1));

        var customer2 = new User
        {
            Username = "maria.santos",
            Email = "maria.santos@email.com",
            FullName = "Maria Santos",
            Role = UserRole.Customer,
            Status = UserStatus.Active
        };
        users.Add(await _userRepository.CreateAsync(customer2));

        // Criar representantes de vendas
        var salesRep1 = new User
        {
            Username = "carlos.vendas",
            Email = "carlos.vendas@empresa.com",
            FullName = "Carlos Vendas",
            Role = UserRole.SalesRep,
            Status = UserStatus.Active
        };
        users.Add(await _userRepository.CreateAsync(salesRep1));

        var salesRep2 = new User
        {
            Username = "ana.vendas",
            Email = "ana.vendas@empresa.com",
            FullName = "Ana Vendas",
            Role = UserRole.SalesRep,
            Status = UserStatus.Active
        };
        users.Add(await _userRepository.CreateAsync(salesRep2));

        return users;
    }

    private async Task CreateTestSalesAsync(List<User> users)
    {
        var customers = users.Where(u => u.Role == UserRole.Customer).ToList();
        var salesReps = users.Where(u => u.Role == UserRole.SalesRep).ToList();

        if (!customers.Any() || !salesReps.Any())
            return;

        // Venda 1 - Produtos com desconto por quantidade
        var sale1 = new Sale
        {
            Customer = customers[0],
            CustomerId = customers[0].Id,
            SalesRep = salesReps[0],
            SalesRepId = salesReps[0].Id,
            SaleDate = DateTime.UtcNow.AddDays(-5),
            PaymentMethod = "Cartão de Crédito",
            Status = SaleStatus.Completed,
            Notes = "Venda com desconto por quantidade"
        };

        // Adicionar itens com diferentes quantidades para testar regras de desconto
        sale1.Items.Add(new SaleItem
        {
            ProductName = "Cerveja Heineken 350ml",
            ProductDescription = "Cerveja premium importada",
            UnitPrice = 8.50m,
            Quantity = 25, // >20 itens - não permitir venda
            DiscountPercentage = 0
        });

        sale1.Items.Add(new SaleItem
        {
            ProductName = "Cerveja Budweiser 350ml",
            ProductDescription = "Cerveja americana",
            UnitPrice = 6.50m,
            Quantity = 15, // 10-20 itens - 20% desconto
            DiscountPercentage = 20
        });

        sale1.Items.Add(new SaleItem
        {
            ProductName = "Cerveja Brahma 350ml",
            ProductDescription = "Cerveja nacional",
            UnitPrice = 4.50m,
            Quantity = 8, // 4+ itens - 10% desconto
            DiscountPercentage = 10
        });

        sale1.Items.Add(new SaleItem
        {
            ProductName = "Refrigerante Coca-Cola 2L",
            ProductDescription = "Refrigerante cola",
            UnitPrice = 12.00m,
            Quantity = 2, // <4 itens - sem desconto
            DiscountPercentage = 0
        });

        // Calcular totais
        foreach (var item in sale1.Items)
        {
            item.CalculateSubtotal();
            item.CalculateFinalAmount();
        }

        sale1.TotalAmount = sale1.Items.Sum(i => i.Subtotal);
        sale1.DiscountAmount = sale1.Items.Sum(i => i.Subtotal - i.FinalAmount);
        sale1.CalculateFinalAmount();

        await _saleRepository.AddAsync(sale1);

        // Venda 2 - Venda simples
        var sale2 = new Sale
        {
            Customer = customers[1],
            CustomerId = customers[1].Id,
            SalesRep = salesReps[1],
            SalesRepId = salesReps[1].Id,
            SaleDate = DateTime.UtcNow.AddDays(-3),
            PaymentMethod = "PIX",
            Status = SaleStatus.Approved,
            Notes = "Venda simples"
        };

        sale2.Items.Add(new SaleItem
        {
            ProductName = "Cerveja Stella Artois 330ml",
            ProductDescription = "Cerveja belga premium",
            UnitPrice = 9.90m,
            Quantity = 6,
            DiscountPercentage = 10
        });

        sale2.Items.Add(new SaleItem
        {
            ProductName = "Refrigerante Pepsi 1L",
            ProductDescription = "Refrigerante cola",
            UnitPrice = 8.50m,
            Quantity = 3,
            DiscountPercentage = 0
        });

        // Calcular totais
        foreach (var item in sale2.Items)
        {
            item.CalculateSubtotal();
            item.CalculateFinalAmount();
        }

        sale2.TotalAmount = sale2.Items.Sum(i => i.Subtotal);
        sale2.DiscountAmount = sale2.Items.Sum(i => i.Subtotal - i.FinalAmount);
        sale2.CalculateFinalAmount();

        await _saleRepository.AddAsync(sale2);

        // Venda 3 - Venda cancelada
        var sale3 = new Sale
        {
            Customer = customers[0],
            CustomerId = customers[0].Id,
            SalesRep = salesReps[0],
            SalesRepId = salesReps[0].Id,
            SaleDate = DateTime.UtcNow.AddDays(-1),
            PaymentMethod = "Dinheiro",
            Status = SaleStatus.Cancelled,
            Notes = "Venda cancelada pelo cliente"
        };

        sale3.Items.Add(new SaleItem
        {
            ProductName = "Cerveja Corona 330ml",
            ProductDescription = "Cerveja mexicana",
            UnitPrice = 11.90m,
            Quantity = 4,
            DiscountPercentage = 10
        });

        // Calcular totais
        foreach (var item in sale3.Items)
        {
            item.CalculateSubtotal();
            item.CalculateFinalAmount();
        }

        sale3.TotalAmount = sale3.Items.Sum(i => i.Subtotal);
        sale3.DiscountAmount = sale3.Items.Sum(i => i.Subtotal - i.FinalAmount);
        sale3.CalculateFinalAmount();

        await _saleRepository.AddAsync(sale3);
    }
}
