using FluentValidation;
using PocketLedger.Business.DTOs;
using PocketLedger.Data.Repositories;

namespace PocketLedger.Business.Validators;

public class CreateTransactionDtoValidator : AbstractValidator<CreateTransactionDto>
{
    public CreateTransactionDtoValidator(ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required.")
            .MustAsync(async (categoryId, ct) => await categoryRepository.ExistsAsync(categoryId, ct))
            .WithMessage("Category does not exist.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be Income or Expense.");

        RuleFor(x => x.OccurredAt)
            .Must(date => date <= DateTime.UtcNow.AddMinutes(1))
            .WithMessage("OccurredAt cannot be in the future.");

        RuleFor(x => x.Note)
            .MaximumLength(500).When(x => x.Note is not null)
            .WithMessage("Note must be at most 500 characters.");

        RuleFor(x => x)
            .MustAsync(async (dto, ct) =>
            {
                var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct);
                return category is null || category.Type == dto.Type;
            })
            .WithMessage("Transaction type must match the category type.");
    }
}

public class UpdateTransactionDtoValidator : AbstractValidator<UpdateTransactionDto>
{
    public UpdateTransactionDtoValidator(ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("Category is required.")
            .MustAsync(async (categoryId, ct) => await categoryRepository.ExistsAsync(categoryId, ct))
            .WithMessage("Category does not exist.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be Income or Expense.");

        RuleFor(x => x.OccurredAt)
            .Must(date => date <= DateTime.UtcNow.AddMinutes(1))
            .WithMessage("OccurredAt cannot be in the future.");

        RuleFor(x => x.Note)
            .MaximumLength(500).When(x => x.Note is not null)
            .WithMessage("Note must be at most 500 characters.");

        RuleFor(x => x)
            .MustAsync(async (dto, ct) =>
            {
                var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct);
                return category is null || category.Type == dto.Type;
            })
            .WithMessage("Transaction type must match the category type.");
    }
}
