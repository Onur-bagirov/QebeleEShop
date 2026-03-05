using MediatR;
using QebeleEShop.Application.CQRS.Categories.Query.Response;
using QebeleEShop.Common.GlobalResponse;
namespace QebeleEShop.Application.CQRS.Categories.Query.Request
{
    public class GetByIdCategoryQueryRequest : IRequest<ResponseModel<GetByIdCategoryQueryResponse>>
    {
        public int Id { get; set; }
    }
}