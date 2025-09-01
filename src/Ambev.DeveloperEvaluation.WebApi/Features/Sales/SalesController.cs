using Microsoft.AspNetCore.Mvc;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Services;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Features.Sales.Models;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales;

/// <summary>
/// Controller for managing sales operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SalesController : BaseController
{
    private readonly ISaleRepository _saleRepository;
    private readonly ISaleService _saleService;
    private readonly IUserRepository _userRepository;

    /// <summary>
    /// Initializes a new instance of SalesController
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="saleService">The sale service</param>
    /// <param name="userRepository">The user repository</param>
    public SalesController(ISaleRepository saleRepository, ISaleService saleService, IUserRepository userRepository)
    {
        _saleRepository = saleRepository;
        _saleService = saleService;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Gets all sales
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of all sales</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithData<List<SaleResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSales(CancellationToken cancellationToken = default)
    {
        var sales = await _saleRepository.GetAllActiveAsync(cancellationToken);
        var response = sales.Select(s => new SaleResponse
        {
            Id = s.Id,
            SaleNumber = s.Id.ToString("N").Substring(0, 8).ToUpper(),
            SaleDate = s.SaleDate,
            CustomerId = s.CustomerId,
            CustomerName = s.Customer?.FullName ?? string.Empty,
            SalesRepId = s.SalesRepId,
            SalesRepName = s.SalesRep?.FullName ?? string.Empty,
            TotalAmount = s.TotalAmount,
            DiscountAmount = s.DiscountAmount,
            FinalAmount = s.FinalAmount,
            PaymentMethod = s.PaymentMethod,
            Status = s.Status,
            Notes = s.Notes,
            Items = s.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                ProductName = i.ProductName,
                ProductDescription = i.ProductDescription,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                DiscountPercentage = i.DiscountPercentage,
                Subtotal = i.Subtotal,
                FinalAmount = i.FinalAmount
            }).ToList()
        }).ToList();

        return Ok(new ApiResponseWithData<List<SaleResponse>>
        {
            Success = true,
            Message = "Sales retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Gets a sale by ID
    /// </summary>
    /// <param name="id">The sale ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The sale details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<SaleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSale(Guid id, CancellationToken cancellationToken = default)
    {
        var sale = await _saleRepository.GetByIdAsync(id, cancellationToken);
        if (sale == null)
        {
            return NotFound(new ApiResponse
            {
                Success = false,
                Message = "Sale not found"
            });
        }

        var response = new SaleResponse
        {
            Id = sale.Id,
            SaleNumber = sale.Id.ToString("N").Substring(0, 8).ToUpper(),
            SaleDate = sale.SaleDate,
            CustomerId = sale.CustomerId,
            CustomerName = sale.Customer?.FullName ?? string.Empty,
            SalesRepId = sale.SalesRepId,
            SalesRepName = sale.SalesRep?.FullName ?? string.Empty,
            TotalAmount = sale.TotalAmount,
            DiscountAmount = sale.DiscountAmount,
            FinalAmount = sale.FinalAmount,
            PaymentMethod = sale.PaymentMethod,
            Status = sale.Status,
            Notes = sale.Notes,
            Items = sale.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                ProductName = i.ProductName,
                ProductDescription = i.ProductDescription,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                DiscountPercentage = i.DiscountPercentage,
                Subtotal = i.Subtotal,
                FinalAmount = i.FinalAmount
            }).ToList()
        };

        return Ok(new ApiResponseWithData<SaleResponse>
        {
            Success = true,
            Message = "Sale retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Creates a new sale
    /// </summary>
    /// <param name="request">The sale creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created sale</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<SaleResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validar se o cliente existe
            var customer = await _userRepository.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customer == null || customer.Role != UserRole.Customer)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid customer ID"
                });
            }

            // Validar se o representante de vendas existe
            var salesRep = await _userRepository.GetByIdAsync(request.SalesRepId, cancellationToken);
            if (salesRep == null || salesRep.Role != UserRole.SalesRep)
            {
                return BadRequest(new ApiResponse
                {
                    Success = false,
                    Message = "Invalid sales representative ID"
                });
            }

            var sale = new Sale
            {
                CustomerId = request.CustomerId,
                SalesRepId = request.SalesRepId,
                SaleDate = DateTime.UtcNow,
                PaymentMethod = request.PaymentMethod,
                Status = SaleStatus.Pending,
                Notes = request.Notes
            };

            // Adicionar itens
            foreach (var itemRequest in request.Items)
            {
                var item = new SaleItem
                {
                    ProductName = itemRequest.ProductName,
                    ProductDescription = itemRequest.ProductDescription,
                    UnitPrice = itemRequest.UnitPrice,
                    Quantity = itemRequest.Quantity,
                    DiscountPercentage = 0 // Será calculado pelo serviço
                };
                sale.Items.Add(item);
            }

            var createdSale = await _saleService.CreateSaleAsync(sale);

            var response = new SaleResponse
            {
                Id = createdSale.Id,
                SaleNumber = createdSale.Id.ToString("N").Substring(0, 8).ToUpper(),
                SaleDate = createdSale.SaleDate,
                CustomerId = createdSale.CustomerId,
                CustomerName = customer.FullName,
                SalesRepId = createdSale.SalesRepId,
                SalesRepName = salesRep.FullName,
                TotalAmount = createdSale.TotalAmount,
                DiscountAmount = createdSale.DiscountAmount,
                FinalAmount = createdSale.FinalAmount,
                PaymentMethod = createdSale.PaymentMethod,
                Status = createdSale.Status,
                Notes = createdSale.Notes,
                Items = createdSale.Items.Select(i => new SaleItemResponse
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    ProductDescription = i.ProductDescription,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    DiscountPercentage = i.DiscountPercentage,
                    Subtotal = i.Subtotal,
                    FinalAmount = i.FinalAmount
                }).ToList()
            };

            return Created($"/api/sales/{createdSale.Id}", new ApiResponseWithData<SaleResponse>
            {
                Success = true,
                Message = "Sale created successfully",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Updates a sale
    /// </summary>
    /// <param name="id">The sale ID</param>
    /// <param name="request">The sale update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponseWithData<SaleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateSale(Guid id, [FromBody] UpdateSaleRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var existingSale = await _saleRepository.GetByIdAsync(id, cancellationToken);
            if (existingSale == null)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Sale not found"
                });
            }

            // Atualizar propriedades básicas
            existingSale.PaymentMethod = request.PaymentMethod;
            existingSale.Notes = request.Notes;

            // Atualizar itens se fornecidos
            if (request.Items != null && request.Items.Any())
            {
                existingSale.Items.Clear();
                foreach (var itemRequest in request.Items)
                {
                    var item = new SaleItem
                    {
                        ProductName = itemRequest.ProductName,
                        ProductDescription = itemRequest.ProductDescription,
                        UnitPrice = itemRequest.UnitPrice,
                        Quantity = itemRequest.Quantity,
                        DiscountPercentage = 0 // Será calculado pelo serviço
                    };
                    existingSale.Items.Add(item);
                }
            }

            var updatedSale = await _saleService.UpdateSaleAsync(existingSale);

            var response = new SaleResponse
            {
                Id = updatedSale.Id,
                SaleNumber = updatedSale.Id.ToString("N").Substring(0, 8).ToUpper(),
                SaleDate = updatedSale.SaleDate,
                CustomerId = updatedSale.CustomerId,
                CustomerName = updatedSale.Customer?.FullName ?? string.Empty,
                SalesRepId = updatedSale.SalesRepId,
                SalesRepName = updatedSale.SalesRep?.FullName ?? string.Empty,
                TotalAmount = updatedSale.TotalAmount,
                DiscountAmount = updatedSale.DiscountAmount,
                FinalAmount = updatedSale.FinalAmount,
                PaymentMethod = updatedSale.PaymentMethod,
                Status = updatedSale.Status,
                Notes = updatedSale.Notes,
                Items = updatedSale.Items.Select(i => new SaleItemResponse
                {
                    Id = i.Id,
                    ProductName = i.ProductName,
                    ProductDescription = i.ProductDescription,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    DiscountPercentage = i.DiscountPercentage,
                    Subtotal = i.Subtotal,
                    FinalAmount = i.FinalAmount
                }).ToList()
            };

            return Ok(new ApiResponseWithData<SaleResponse>
            {
                Success = true,
                Message = "Sale updated successfully",
                Data = response
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Cancels a sale
    /// </summary>
    /// <param name="id">The sale ID</param>
    /// <param name="request">The cancellation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CancelSale(Guid id, [FromBody] CancelSaleRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id, cancellationToken);
            if (sale == null)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Sale not found"
                });
            }

            await _saleService.CancelSaleAsync(id, request.Reason);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Sale cancelled successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Approves a sale
    /// </summary>
    /// <param name="id">The sale ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    [HttpPost("{id}/approve")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ApproveSale(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id, cancellationToken);
            if (sale == null)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Sale not found"
                });
            }

            await _saleService.ApproveSaleAsync(id);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Sale approved successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Completes a sale
    /// </summary>
    /// <param name="id">The sale ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    [HttpPost("{id}/complete")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteSale(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var sale = await _saleRepository.GetByIdAsync(id, cancellationToken);
            if (sale == null)
            {
                return NotFound(new ApiResponse
                {
                    Success = false,
                    Message = "Sale not found"
                });
            }

            await _saleService.CompleteSaleAsync(id);

            return Ok(new ApiResponse
            {
                Success = true,
                Message = "Sale completed successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Gets sales by customer ID
    /// </summary>
    /// <param name="customerId">The customer ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of sales for the customer</returns>
    [HttpGet("customer/{customerId}")]
    [ProducesResponseType(typeof(ApiResponseWithData<List<SaleResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSalesByCustomer(Guid customerId, CancellationToken cancellationToken = default)
    {
        var sales = await _saleRepository.GetByCustomerIdAsync(customerId, cancellationToken);
        var response = sales.Select(s => new SaleResponse
        {
            Id = s.Id,
            SaleNumber = s.Id.ToString("N").Substring(0, 8).ToUpper(),
            SaleDate = s.SaleDate,
            CustomerId = s.CustomerId,
            CustomerName = s.Customer?.FullName ?? string.Empty,
            SalesRepId = s.SalesRepId,
            SalesRepName = s.SalesRep?.FullName ?? string.Empty,
            TotalAmount = s.TotalAmount,
            DiscountAmount = s.DiscountAmount,
            FinalAmount = s.FinalAmount,
            PaymentMethod = s.PaymentMethod,
            Status = s.Status,
            Notes = s.Notes,
            Items = s.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                ProductName = i.ProductName,
                ProductDescription = i.ProductDescription,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                DiscountPercentage = i.DiscountPercentage,
                Subtotal = i.Subtotal,
                FinalAmount = i.FinalAmount
            }).ToList()
        }).ToList();

        return Ok(new ApiResponseWithData<List<SaleResponse>>
        {
            Success = true,
            Message = "Customer sales retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Gets sales by status
    /// </summary>
    /// <param name="status">The sale status</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of sales with the specified status</returns>
    [HttpGet("status/{status}")]
    [ProducesResponseType(typeof(ApiResponseWithData<List<SaleResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSalesByStatus(SaleStatus status, CancellationToken cancellationToken = default)
    {
        var sales = await _saleRepository.GetByStatusAsync(status, cancellationToken);
        var response = sales.Select(s => new SaleResponse
        {
            Id = s.Id,
            SaleNumber = s.Id.ToString("N").Substring(0, 8).ToUpper(),
            SaleDate = s.SaleDate,
            CustomerId = s.CustomerId,
            CustomerName = s.Customer?.FullName ?? string.Empty,
            SalesRepId = s.SalesRepId,
            SalesRepName = s.SalesRep?.FullName ?? string.Empty,
            TotalAmount = s.TotalAmount,
            DiscountAmount = s.DiscountAmount,
            FinalAmount = s.FinalAmount,
            PaymentMethod = s.PaymentMethod,
            Status = s.Status,
            Notes = s.Notes,
            Items = s.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                ProductName = i.ProductName,
                ProductDescription = i.ProductDescription,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                DiscountPercentage = i.DiscountPercentage,
                Subtotal = i.Subtotal,
                FinalAmount = i.FinalAmount
            }).ToList()
        }).ToList();

        return Ok(new ApiResponseWithData<List<SaleResponse>>
        {
            Success = true,
            Message = $"Sales with status {status} retrieved successfully",
            Data = response
        });
    }

    /// <summary>
    /// Gets sales summary
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Sales summary</returns>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(ApiResponseWithData<SalesSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSalesSummary(CancellationToken cancellationToken = default)
    {
        var startDate = DateTime.UtcNow.AddDays(-30); // Últimos 30 dias
        var endDate = DateTime.UtcNow;
        var summary = await _saleService.GetSalesSummaryAsync(startDate, endDate);
        var response = new SalesSummaryResponse
        {
            TotalSales = summary.TotalSales,
            TotalAmount = summary.TotalRevenue,
            AverageAmount = summary.TotalSales > 0 ? summary.TotalRevenue / summary.TotalSales : 0,
            PendingSales = summary.PendingSales,
            ApprovedSales = 0, // Não disponível no summary atual
            CompletedSales = summary.CompletedSales,
            CancelledSales = summary.CancelledSales
        };

        return Ok(new ApiResponseWithData<SalesSummaryResponse>
        {
            Success = true,
            Message = "Sales summary retrieved successfully",
            Data = response
        });
    }
}
