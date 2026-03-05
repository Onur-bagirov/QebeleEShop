using MediatR;
using QebeleEShop.Application.CQRS.Product.Query.Respones;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Product.Query.Request
{
    public class GetByIdProductQueryRequest : IRequest<ResponseModel<GetByIdProductQueryResponse>>
    {
        public int Id {  get; set; }
    }
}