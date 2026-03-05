using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;
using  QebeleEShop.Application.CQRS.Product.Command.Request;
namespace QebeleEShop.Application.CQRS.Product.Handler.CommandHandler
{
    class CreateProductCommandHandler : IRequestHandler<CreateProductCommandRequest,ResponseModel<CreateProductCommandResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<CreateProductCommandResponse>> Handle(CreateProductCommandRequest request,CancellationToken cancellationToken)
        {
            var product = new Domain.Entities.Product
            {
                Name = request.Name,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            await _unitOfWork.ProductRepository.AddAsync(product);
            await _unitOfWork.Save();

            var response = new CreateProductCommandResponse
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId
            };

            return new ResponseModel<CreateProductCommandResponse>(response);
        }
    }
}