using MediatR;
using SolutionExplorer.KMS.Application.Dtos;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Queries
{
    public class GetProductQuery : IRequest<HandlerResponse<ProductDisplayDto>>
    {
        public int Id { get; }

        public GetProductQuery(int id)
        {
            this.Id = id;
        }
    }
}
