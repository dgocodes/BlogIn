using ErrorOr;
using FluentValidation;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlogIn.Domain.Common.Primitives;
public abstract class NotifiableObject
{
    [NotMapped]
    public bool HasErrors { get { return Errors.Any(); } }

    [NotMapped]
    public List<Error> Errors { get; private set; }

    public void Validate<TModel>(TModel model, AbstractValidator<TModel> validator)
    {
        var validationResult = validator.Validate(model);

        Errors = validationResult.Errors
                           .Select(x => Error.Validation(x.PropertyName, x.ErrorMessage))
                           .ToList();
    }
}