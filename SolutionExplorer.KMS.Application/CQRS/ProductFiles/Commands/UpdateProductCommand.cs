using MediatR;
using SolutionExplorer.KMS.Application.Dtos;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands
{
    public class UpdateProductCommand : IRequest<HandlerResponse<ProductDisplayDto>>
    {
        public ProductCreateDto Product { get; }

        public UpdateProductCommand(ProductCreateDto product)
        {
            this.Product = product;
        }
    }
}
