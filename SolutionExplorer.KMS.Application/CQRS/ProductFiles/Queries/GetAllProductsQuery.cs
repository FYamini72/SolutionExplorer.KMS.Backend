using MediatR;
using SolutionExplorer.KMS.Application.Dtos;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Queries
{
    public class GetAllProductsQuery : IRequest<HandlerResponse<BaseGridDto<ProductDisplayDto>>>
    {
        public ProductSearchDto? SearchDto { get; }

        public GetAllProductsQuery(ProductSearchDto? searchDto)
        {
            this.SearchDto = searchDto;
        }
    }
}
