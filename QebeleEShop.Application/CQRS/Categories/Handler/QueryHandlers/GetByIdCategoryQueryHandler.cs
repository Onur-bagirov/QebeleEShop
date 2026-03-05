using MediatR;
using QebeleEShop.Application.CQRS.Categories.Query.Request;
using QebeleEShop.Application.CQRS.Categories.Query.Response;
using QebeleEShop.Common.GlobalResponse;
using QebeleEShop.Repository.Common;

namespace QebeleEShop.Application.CQRS.Categories.Handler.QueryHandlers
{
    class GetByIdCategoryQueryHandler : IRequestHandler<GetByIdCategoryQueryRequest, ResponseModel<GetByIdCategoryQueryResponse>>
    {
        private readonly IUnitOfWork unitOfWork;

        public GetByIdCategoryQueryHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<ResponseModel<GetByIdCategoryQueryResponse>> Handle(GetByIdCategoryQueryRequest request, CancellationToken cancellationToken)
        {
            var category = await unitOfWork.CategoryRepository.GetByIdAsync(request.Id);
            if (category != null)
            {
                var response = new GetByIdCategoryQueryResponse
                {
                    Id = category.Id,
                    Name = category.Name,
                };
                return new ResponseModel<GetByIdCategoryQueryResponse>(response);
            }
            return new ResponseModel<GetByIdCategoryQueryResponse>(null);
        }
    }
}