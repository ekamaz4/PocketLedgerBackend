using Microsoft.AspNetCore.Mvc;
using PocketLedger.API.Models;
using PocketLedger.Business.DTOs;
using PocketLedger.Business.Services;
using PocketLedger.Entities.Enums;

namespace PocketLedger.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TransactionDto>>>> GetFiltered(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? categoryId,
        [FromQuery] TransactionType? type,
        CancellationToken cancellationToken)
    {
        var data = await _transactionService.GetFilteredAsync(from, to, categoryId, type, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<TransactionDto>>.Ok(data));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> GetById(int id, CancellationToken cancellationToken)
    {
        var data = await _transactionService.GetByIdAsync(id, cancellationToken);
        return Ok(ApiResponse<TransactionDto>.Ok(data));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> Create(
        [FromBody] CreateTransactionDto dto,
        CancellationToken cancellationToken)
    {
        var data = await _transactionService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = data.Id }, ApiResponse<TransactionDto>.Ok(data, "Transaction created."));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<TransactionDto>>> Update(
        int id,
        [FromBody] UpdateTransactionDto dto,
        CancellationToken cancellationToken)
    {
        var data = await _transactionService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ApiResponse<TransactionDto>.Ok(data, "Transaction updated."));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> Delete(int id, CancellationToken cancellationToken)
    {
        await _transactionService.DeleteAsync(id, cancellationToken);
        return Ok(ApiResponse.Ok("Transaction deleted."));
    }
}
