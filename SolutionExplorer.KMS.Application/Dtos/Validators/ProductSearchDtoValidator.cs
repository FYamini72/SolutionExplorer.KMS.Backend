using FluentValidation;
using FluentValidation.Results;

namespace SolutionExplorer.KMS.Application.Dtos.Validators
{
    public class ProductSearchDtoValidator : AbstractValidator<ProductSearchDto>
    {
        public ProductSearchDtoValidator()
        {
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<ProductSearchDto> context, CancellationToken cancellation = default)
        {
            RuleFor(x => x.Tedad)
                .GreaterThan(0)
                .WithMessage("تعداد باید بیشتر از صفر باشد")
                .When(x => x.Tedad.HasValue);

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("قیمت باید بیشتر از صفر باشد")
                .When(x => x.Price.HasValue);

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
