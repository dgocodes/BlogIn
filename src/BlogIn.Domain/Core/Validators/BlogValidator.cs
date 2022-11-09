using BlogIn.Domain.Core.Entities;
using FluentValidation;

namespace BlogIn.Domain.Core.Validators;
internal class BlogValidator : AbstractValidator<Blog>
{
    public static readonly BlogValidator Instance = new();

    private BlogValidator()
    {
        RuleFor(x => x.Name)
           .NotEmpty()
               .WithMessage("Name should not be empty or null")
           .MinimumLength(3)
               .WithMessage("Name should be at least 3 characters long")
           .MaximumLength(255)
               .WithMessage("Name should be at most 30 characters long");

    }
}
