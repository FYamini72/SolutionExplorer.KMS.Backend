using Microsoft.AspNetCore.Http;

namespace SolutionExplorer.KMS.Application.Dtos
{
    public class ProductCreateDto : BaseDto
    {
        /// <summary>
        /// نام محصول
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// توضیحات محصول
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// تعداد
        /// </summary>
        public int? Tedad { get; set; }

        /// <summary>
        /// قیمت
        /// </summary>
        public decimal? Price { get; set; }

        /// <summary>
        /// فایل پیوست شده
        /// </summary>
        public IFormFile? SelectedFile { get; set; }
    }
}
