using AutoMapper;
using FluentValidation;
using PocketLedger.Business.DTOs;
using PocketLedger.Business.Exceptions;
using PocketLedger.Data.Repositories;
using PocketLedger.Entities;
using PocketLedger.Entities.Enums;

namespace PocketLedger.Business.Services;

public interface ITransactionService
{
    Task<IReadOnlyList<TransactionDto>> GetFilteredAsync(
        DateTime? from,
        DateTime? to,
        int? categoryId,
        TransactionType? type,
        CancellationToken cancellationToken = default);

    Task<TransactionDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TransactionDto> CreateAsync(CreateTransactionDto dto, CancellationToken cancellationToken = default);
    Task<TransactionDto> UpdateAsync(int id, UpdateTransactionDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateTransactionDto> _createValidator;
    private readonly IValidator<UpdateTransactionDto> _updateValidator;

    public TransactionService(
        ITransactionRepository repository,
        IMapper mapper,
        IValidator<CreateTransactionDto> createValidator,
        IValidator<UpdateTransactionDto> updateValidator)
    {
        _repository = repository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<TransactionDto>> GetFilteredAsync(
        DateTime? from,
        DateTime? to,
        int? categoryId,
        TransactionType? type,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _repository.GetFilteredAsync(from, to, categoryId, type, cancellationToken);
        return _mapper.Map<IReadOnlyList<TransactionDto>>(transactions);
    }

    public async Task<TransactionDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Transaction with id {id} was not found.");

        return _mapper.Map<TransactionDto>(transaction);
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_createValidator, dto, cancellationToken);

        var transaction = _mapper.Map<Transaction>(dto);
        transaction.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(transaction, cancellationToken);
        var withCategory = await _repository.GetByIdAsync(created.Id, cancellationToken)
            ?? created;

        return _mapper.Map<TransactionDto>(withCategory);
    }

    public async Task<TransactionDto> UpdateAsync(int id, UpdateTransactionDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_updateValidator, dto, cancellationToken);

        var transaction = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Transaction with id {id} was not found.");

        _mapper.Map(dto, transaction);
        await _repository.UpdateAsync(transaction, cancellationToken);

        var updated = await _repository.GetByIdAsync(id, cancellationToken) ?? transaction;
        return _mapper.Map<TransactionDto>(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var transaction = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Transaction with id {id} was not found.");

        await _repository.DeleteAsync(transaction, cancellationToken);
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T dto, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(dto, cancellationToken);
        if (!result.IsValid)
        {
            throw new BusinessValidationException(
                result.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
    }
}
