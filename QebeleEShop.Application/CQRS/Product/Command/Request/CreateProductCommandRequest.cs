using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Product.Command.Request
{
    public class CreateProductCommandRequest : IRequest<ResponseModel<CreateProductCommandResponse>>
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
    }
}