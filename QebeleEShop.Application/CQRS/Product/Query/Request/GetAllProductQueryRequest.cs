using MediatR;
using QebeleEShop.Application.CQRS.Product.Query.Respones;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Product.Query.Request
{
    public class GetAllProductQueryRequest : IRequest<Pagination<GetAllProductQueryResponse>>
    {
        public int Limit { get; set; } = 15;
        public int Page { get; set; } = 1;
    }
}