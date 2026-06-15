using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SolutionExplorer.KMS.Application.CQRS.ProductFiles.Queries;
using SolutionExplorer.KMS.Application.Dtos;
using SolutionExplorer.KMS.Application.Services.Interfaces;
using SolutionExplorer.KMS.Domain.Entities;

namespace SolutionExplorer.KMS.Application.CQRS.ProductFiles.Handlers
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, HandlerResponse<BaseGridDto<ProductDisplayDto>>>
    {
        private readonly IBaseService<Product> _service;

        public GetAllProductsQueryHandler(IBaseService<Product> service)
        {
            _service = service;
        }

        public async Task<HandlerResponse<BaseGridDto<ProductDisplayDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var items = _service
                .GetAll()
                .Include(x => x.AttachmentFile)
                .AsQueryable();

            var totalCount = await items.CountAsync();

            if (request.SearchDto != null)
            {
                if (!request.SearchDto.GetAllItems)
                {
                    if (request.SearchDto.Id.HasValue)
                        items = items.Where(x => x.Id == request.SearchDto.Id);

                    if (!string.IsNullOrEmpty(request.SearchDto.Title))
                        items = items.Where(x => x.Title.Contains(request.SearchDto.Title));

                    if (request.SearchDto.Tedad.HasValue)
                        items = items.Where(x => x.Tedad == request.SearchDto.Tedad.Value);

                    if (request.SearchDto.Price.HasValue)
                        items = items.Where(x => x.Price == request.SearchDto.Price.Value);

                    if (!request.SearchDto.Take.HasValue || request.SearchDto.Take <= 0)
                        request.SearchDto.Take = 10;

                    if (!request.SearchDto.Skip.HasValue || request.SearchDto.Skip < 0)
                        request.SearchDto.Skip = 0;

                    totalCount = await items.CountAsync();
                    items = items.Skip(request.SearchDto.Skip.Value).Take(request.SearchDto.Take.Value);
                }
            }

            var response = new BaseGridDto<ProductDisplayDto>()
            {
                Data = items.Adapt<List<ProductDisplayDto>>(),
                TotalCount = totalCount
            };
            return response;
        }
    }
}
