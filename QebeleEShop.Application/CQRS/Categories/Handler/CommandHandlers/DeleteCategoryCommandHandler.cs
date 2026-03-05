using MediatR;
using QebeleEShop.Application.CQRS.Categories.Command.Request;
using QebeleEShop.Application.CQRS.Categories.Command.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;
using System.Reflection.Metadata;

namespace QebeleEShop.Application.CQRS.Categories.Handler.CommandHandlers
{
    class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommandRequest, ResponseModel<DeleteCategoryCommandResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        public DeleteCategoryCommandHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<ResponseModel<DeleteCategoryCommandResponse>> Handle(DeleteCategoryCommandRequest request, CancellationToken cancellationToken)
        {
            var category = await unitOfWork.CategoryRepository.GetByIdAsync(request.id);
            //var products = unitOfWork.CategoryRepository.GetAll().Where(c => c.Id == request.id).SelectMany(c => c.Products).ToList();

            if (category != null)
            {
                unitOfWork.CategoryRepository.Delete(request.id);
                await unitOfWork.Save();

                //foreach (var product in products)
                //{
                //    // Empty the category reference of the product
                //}

                var response = new DeleteCategoryCommandResponse
                {
                    Id = category.Id,
                    Name = category.Name,
                };

                return new ResponseModel<DeleteCategoryCommandResponse>(response);
            }

            return new ResponseModel<DeleteCategoryCommandResponse>(null);
        }
    }
}