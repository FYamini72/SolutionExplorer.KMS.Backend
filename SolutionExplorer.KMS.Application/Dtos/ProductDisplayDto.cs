namespace SolutionExplorer.KMS.Application.Dtos
{
    public class ProductDisplayDto : BaseDto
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
        public int Tedad { get; set; }

        /// <summary>
        /// قیمت
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// شناسه فایل پیوست شده
        /// </summary>
        public int? AttachmentFileId { get; set; }

        /// <summary>
        /// نام فایل پیوست شده
        /// </summary>
        public string? AttachmentFileName { get; set; }
    }
}
