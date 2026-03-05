using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Request;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Product.Handler.CommandHandler
{
    class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommandRequest, ResponseModel<UpdateProductCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<UpdateProductCommandResponse>> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);

            if (product != null)
            {
                product.Name = request.Name;
                _unitOfWork.ProductRepository.UpdateAsync(product);
                await _unitOfWork.Save();

                var updateProduct = new UpdateProductCommandResponse
                {
                    Id = request.Id,
                    Name = request.Name,
                    Price = request.Price,
                    CategoryId = request.CategoryId,
                };

                return new ResponseModel<UpdateProductCommandResponse>(updateProduct);
            }

            return new ResponseModel<UpdateProductCommandResponse>(null);
        }
    }
}
