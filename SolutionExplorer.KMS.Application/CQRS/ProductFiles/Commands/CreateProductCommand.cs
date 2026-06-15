using MediatR;
using SolutionExplorer.KMS.Application.Dtos;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands
{
    public class CreateProductCommand : IRequest<HandlerResponse<ProductDisplayDto>>
    {
        public ProductCreateDto Product { get; }

        public CreateProductCommand(ProductCreateDto product)
        {
            this.Product = product;
        }
    }
}
