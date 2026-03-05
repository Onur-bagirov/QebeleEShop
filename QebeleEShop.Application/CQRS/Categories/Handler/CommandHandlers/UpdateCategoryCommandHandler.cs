using MediatR;
using QebeleEShop.Application.CQRS.Categories.Command.Request;
using QebeleEShop.Application.CQRS.Categories.Command.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Categories.Handler.CommandHandlers
{
    class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommandRequest, ResponseModel<UpdateCategoryCommandResponse>>
    {
        private readonly IUnitOfWork unitOfWork;

        public UpdateCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<UpdateCategoryCommandResponse>> Handle(UpdateCategoryCommandRequest request, CancellationToken cancellationToken)
        {
            var category = await unitOfWork.CategoryRepository.GetByIdAsync(request.Id);
            if (category != null)
            {
                category.Name = request.Name;
                unitOfWork.CategoryRepository.UpdateAsync(category);
                await unitOfWork.Save();
                var response = new UpdateCategoryCommandResponse
                {
                    Id = category.Id,
                    Name = category.Name,
                };
                return new ResponseModel<UpdateCategoryCommandResponse>(response);
            }
            return new ResponseModel<UpdateCategoryCommandResponse>(null);
        }
    }
}