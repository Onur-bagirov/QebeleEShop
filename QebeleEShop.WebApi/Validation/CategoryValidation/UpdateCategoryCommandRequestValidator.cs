using FluentValidation;
using QebeleEShop.Application.CQRS.Categories.Command.Request;
namespace QebeleEShop.WebApi.Validation.CategoryValidation
{
    public class UpdateCategoryCommandRequestValidator : AbstractValidator<UpdateCategoryCommandRequest>
    {
        public UpdateCategoryCommandRequestValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.").MinimumLength(3).WithMessage("Min lenght 3").MaximumLength(15).WithMessage("Max lenght 15");
        }
    }
}