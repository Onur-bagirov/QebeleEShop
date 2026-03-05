using FluentValidation;
using QebeleEShop.Application.CQRS.Categories.Command.Request;

namespace QebeleEShop.WebApi.Validation.CategoryValidation
{
    public class CreateCategoryCommandRequestValidator : AbstractValidator<CreateCategoryCommandRequest>
    {
        public CreateCategoryCommandRequestValidator()
        {
            RuleFor(r => r.Name)
                .NotEmpty().WithMessage("Catgeory name can't be empty")
                .MaximumLength(15).WithMessage("Max lenght 15")
                .MinimumLength(3).WithMessage("Min lenght 3");
        }
    }
}
