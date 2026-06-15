using MediatR;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands
{
    public class DeleteProductCommand : IRequest<HandlerResponse<bool>>
    {
        public int Id { get; }

        public DeleteProductCommand(int id)
        {
            this.Id = id;
        }
    }
}
