using Mapster;
using MediatR;
using SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands;
using SolutionExplorer.KMS.Application.Dtos;
using SolutionExplorer.KMS.Application.Services.Interfaces;
using SolutionExplorer.KMS.Domain.Entities;
using SolutionExplorer.KMS.Domain.Enums;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Handlers
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, HandlerResponse<ProductDisplayDto>>
    {
        private readonly IBaseService<Product> _service;
        private readonly IAttachmentFileService _attachmentFileService;

        public CreateProductCommandHandler(IBaseService<Product> service, IAttachmentFileService attachmentFileService)
        {
            _service = service;
            _attachmentFileService = attachmentFileService;
        }

        public async Task<HandlerResponse<ProductDisplayDto>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = request.Product.Adapt<Product>();

            if (request.Product.SelectedFile != null)
                product.AttachmentFile = await _attachmentFileService.UploadFile(request.Product.SelectedFile, FileCategory.ProductAttachment, cancellationToken);

            var result = await _service.AddAsync(product, cancellationToken);

            if (result.AttachmentFileId.HasValue && result.AttachmentFile == null)
                result.AttachmentFile = await _attachmentFileService.GetByIdAsync(cancellationToken, result.AttachmentFileId);

            return result.Adapt<ProductDisplayDto>();
        }
    }
}
