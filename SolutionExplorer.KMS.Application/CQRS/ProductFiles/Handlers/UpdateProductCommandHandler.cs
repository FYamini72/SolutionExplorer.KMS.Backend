using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SolutionExplorer.KMS.Application.CQRS.ProductFiles.Commands;
using SolutionExplorer.KMS.Application.Dtos;
using SolutionExplorer.KMS.Application.Services.Interfaces;
using SolutionExplorer.KMS.Domain.Entities;
using SolutionExplorer.KMS.Domain.Enums;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, HandlerResponse<ProductDisplayDto>>
    {
        private readonly IBaseService<Product> _service;
        private readonly IAttachmentFileService _attachmentFileService;

        public UpdateProductCommandHandler(IBaseService<Product> service, IAttachmentFileService attachmentFileService)
        {
            _service = service;
            _attachmentFileService = attachmentFileService;
        }

        public async Task<HandlerResponse<ProductDisplayDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var obj = await _service
                .GetAll()
                .Include(x => x.AttachmentFile)
                .FirstOrDefaultAsync(x => x.Id == request.Product.Id, cancellationToken);

            if (obj == null)
                return new(false, "رکورد مورد نظر یافت نشد", null);

            if (obj.AttachmentFileId.HasValue && request.Product.SelectedFile != null && request.Product.SelectedFile.Length > 0)
            {
                await _attachmentFileService.DeleteAsync(obj.AttachmentFileId.Value, cancellationToken);
                obj.AttachmentFile = await _attachmentFileService.UploadFile(request.Product.SelectedFile, FileCategory.ProductAttachment, cancellationToken);
            }

            request.Product.Adapt(obj);
            var result = await _service.UpdateAsync(obj, cancellationToken);

            if (result.AttachmentFileId.HasValue && result.AttachmentFile == null)
                result.AttachmentFile = await _attachmentFileService.GetByIdAsync(cancellationToken, result.AttachmentFileId);

            return result.Adapt<ProductDisplayDto>();
        }
    }
}
