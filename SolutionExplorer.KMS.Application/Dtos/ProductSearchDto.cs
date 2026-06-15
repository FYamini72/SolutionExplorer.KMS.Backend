namespace SolutionExplorer.KMS.Application.Dtos
{
    public class ProductSearchDto : BaseSearchDto
    {
        /// <summary>
        /// نام محصول
        /// </summary>
        public string? Title { get; set; }

        /// <summary>
        /// تعداد
        /// </summary>
        public int? Tedad { get; set; }

        /// <summary>
        /// قیمت
        /// </summary>
        public decimal? Price { get; set; }
    }
}
