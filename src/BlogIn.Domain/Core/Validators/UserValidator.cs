using BlogIn.Domain.Core.Entities;
using FluentValidation;

namespace BlogIn.Domain.Core.Validators;

internal class UserValidator : AbstractValidator<User>
{
    public static readonly UserValidator Instance = new();

	public UserValidator()
	{
        RuleFor(x => x.Name)
         .NotEmpty()
             .WithMessage("Name should not be empty or null")
         .MinimumLength(3)
             .WithMessage("Name should be at least 2 characters long")
         .MaximumLength(255)
             .WithMessage("Name should be at most 45 characters long");

        RuleFor(x => x.Email)
        .NotEmpty()
           .WithMessage("Name should not be empty or null")
        .MinimumLength(3)
           .WithMessage("Name should be at least 2 characters long")
        .MaximumLength(255)
           .WithMessage("Name should be at most 30 characters long");
    }
}
