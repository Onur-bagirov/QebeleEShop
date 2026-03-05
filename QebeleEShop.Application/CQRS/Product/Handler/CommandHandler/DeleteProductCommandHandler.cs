using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Request;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;
namespace QebeleEShop.Application.CQRS.Product.Handler.CommandHandler
{
    class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommandRequest,ResponseModel<DeleteProductCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork; 
        }

        public async Task <ResponseModel<DeleteProductCommandResponse>> Handle(DeleteProductCommandRequest request,CancellationToken cancellation)
        {
            var product = await _unitOfWork.ProductRepository.GetByIdAsync(request.Id);

            if (product != null)
            {
                _unitOfWork.ProductRepository.Delete(request.Id);
                await _unitOfWork.Save();

                var response = new DeleteProductCommandResponse
                {
                    Id = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    CategoryId = product.CategoryId,
                };

                return new ResponseModel<DeleteProductCommandResponse>(response);
            }

            return new ResponseModel<DeleteProductCommandResponse>(null);
        }
    }
}