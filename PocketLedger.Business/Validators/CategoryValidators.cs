using FluentValidation;
using PocketLedger.Business.DTOs;

namespace PocketLedger.Business.Validators;

public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
{
    public CreateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(100).WithMessage("Category name must be at most 100 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be Income or Expense.");

        RuleFor(x => x.Color)
            .MaximumLength(20).When(x => x.Color is not null)
            .WithMessage("Color must be at most 20 characters.");
    }
}

public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
{
    public UpdateCategoryDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Category name is required.")
            .MaximumLength(100).WithMessage("Category name must be at most 100 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Type must be Income or Expense.");

        RuleFor(x => x.Color)
            .MaximumLength(20).When(x => x.Color is not null)
            .WithMessage("Color must be at most 20 characters.");
    }
}
