using MediatR;
using QebeleEShop.Application.CQRS.Product.Command.Respones;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Product.Command.Request
{
    public class UpdateProductCommandRequest : IRequest<ResponseModel<UpdateProductCommandResponse>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int CategoryId { get; set; }
    }
}