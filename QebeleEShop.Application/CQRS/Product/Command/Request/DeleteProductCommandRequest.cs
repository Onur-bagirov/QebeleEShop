using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Product.Command.Request
{
    public class DeleteProductCommandRequest : IRequest<ResponseModel<DeleteProductCommandResponse>>
    {
        public int Id { get; set; }
    }
}