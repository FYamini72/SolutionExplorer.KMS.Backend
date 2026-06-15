using FluentValidation;
using FluentValidation.Results;

namespace SolutionExplorer.KMS.Application.Dtos.Validators
{
    public class ProductCreateDtoValidator : AbstractValidator<ProductCreateDto>
    {
        public ProductCreateDtoValidator()
        {
        }

        public override async Task<ValidationResult> ValidateAsync(ValidationContext<ProductCreateDto> context, CancellationToken cancellation = default)
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("وارد کردن نام محصول الزامی است")
                .NotNull()
                .WithMessage("وارد کردن نام محصول الزامی است");

            RuleFor(x => x.Tedad)
                .NotEmpty()
                .WithMessage("وارد کردن تعداد الزامی است")
                .NotNull()
                .WithMessage("وارد کردن تعداد الزامی است")
                .GreaterThan(0)
                .WithMessage("تعداد باید بیشتر از صفر باشد");

            RuleFor(x => x.Price)
                .NotEmpty()
                .WithMessage("وارد کردن قیمت الزامی است")
                .NotNull()
                .WithMessage("وارد کردن قیمت الزامی است")
                .GreaterThan(0)
                .WithMessage("قیمت باید بیشتر از صفر باشد");

            return await base.ValidateAsync(context, cancellation);
        }
    }
}
