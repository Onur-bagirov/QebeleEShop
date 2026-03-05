using FluentValidation;
using QebeleEShop.Application.CQRS.Product.Command.Request;

namespace QebeleEShop.WebApi.Validation.ProductValidation
{
    public class DeleteProductCommandRequestValidator : AbstractValidator<DeleteProductCommandRequest>
    {
        public DeleteProductCommandRequestValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Id must be greater than 0.").NotEmpty();
        }
    }
}
