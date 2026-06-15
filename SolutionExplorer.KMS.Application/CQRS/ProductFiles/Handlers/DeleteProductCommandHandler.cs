using MediatR;
using SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands;
using SolutionExplorer.KMS.Application.Services.Interfaces;
using SolutionExplorer.KMS.Domain.Entities;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Handlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, HandlerResponse<bool>>
    {
        private readonly IBaseService<Product> _service;
        private readonly IAttachmentFileService _attachmentFileService;

        public DeleteProductCommandHandler(IBaseService<Product> service, IAttachmentFileService attachmentFileService)
        {
            _service = service;
            _attachmentFileService = attachmentFileService;
        }

        public async Task<HandlerResponse<bool>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var obj = await _service.GetByIdAsync(cancellationToken, request.Id);

            if (obj == null)
                return new(false, "رکورد موردنظر یافت نشد", false);

            if (obj.AttachmentFileId.HasValue)
                await _attachmentFileService.DeleteAsync(obj.AttachmentFileId.Value, cancellationToken);

            await _service.DeleteAsync(obj, cancellationToken);
            return true;
        }
    }
}
