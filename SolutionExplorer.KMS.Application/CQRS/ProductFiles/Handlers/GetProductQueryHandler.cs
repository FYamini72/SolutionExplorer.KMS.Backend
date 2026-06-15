using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SolutionExplorer.KMS.Application.CQRS.ProductFiles.Queries;
using SolutionExplorer.KMS.Application.Dtos;
using SolutionExplorer.KMS.Application.Services.Interfaces;
using SolutionExplorer.KMS.Domain.Entities;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Handlers
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, HandlerResponse<ProductDisplayDto>>
    {
        private readonly IBaseService<Product> _service;

        public GetProductQueryHandler(IBaseService<Product> service)
        {
            _service = service;
        }

        public async Task<HandlerResponse<ProductDisplayDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var obj = await _service
                .GetAll()
                .Include(x => x.AttachmentFile)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (obj == null)
                return new(false, "رکورد موردنظر یافت نشد", null);

            return obj.Adapt<ProductDisplayDto>();
        }
    }
}
