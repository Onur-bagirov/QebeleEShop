using FluentValidation;
using QebeleEShop.Application.CQRS.Categories.Command.Request;

namespace QebeleEShop.WebApi.Validation.CategoryValidation
{
    public class DeleteCategoryCommandRequestValidator : AbstractValidator<DeleteCategoryCommandRequest>
    {
        public DeleteCategoryCommandRequestValidator()
        {
            RuleFor(x=> x.id)
                .GreaterThan(0).WithMessage("Id can not be empty");
        }
    }
}