using FluentValidation;
using QebeleEShop.Application.CQRS.Product.Command.Request;

namespace QebeleEShop.WebApi.Validation.ProductValidation
{
    public class CreateProductCommandRequestValidator : AbstractValidator<CreateProductCommandRequest>
    {
        public CreateProductCommandRequestValidator()
        {
            RuleFor(c => c.Name).NotEmpty().WithMessage("Name is required.").MaximumLength(15).WithMessage("Max length 15").MinimumLength(3).WithMessage("Min length 3");
            RuleFor(c => c.Price).GreaterThan(0).WithMessage("Price must be greater than zero.").NotEmpty();
            RuleFor(c => c.CategoryId).GreaterThan(0).WithMessage("CategoryId must be greater than zero.").NotEmpty();
        }
    }
}
