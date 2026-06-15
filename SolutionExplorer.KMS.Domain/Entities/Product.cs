using System.ComponentModel.DataAnnotations.Schema;

namespace SolutionExplorer.KMS.Domain.Entities
{
    /// <summary>
    /// اطلاعات محصول را نگهداری می‌کند.
    /// </summary>
    public class Product : BaseEntity
    {
        /// <summary>
        /// نام محصول
        /// </summary>
        public string Title { get; set; }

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
        [ForeignKey(nameof(AttachmentFileId))]
        public AttachmentFile? AttachmentFile { get; set; }
    }
}
