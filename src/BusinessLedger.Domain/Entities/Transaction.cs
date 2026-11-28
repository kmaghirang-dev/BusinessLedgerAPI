using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessLedger.Domain.Entities
{
    public class Transaction
    {
        [Key]
        public Guid TransactionId { get; set; }
        [MaxLength(450)]
        public string OwnerId { get; set; } = string.Empty;
        public Guid? BusinessRecordId { get; set; }
        public Guid TransactionTypeId { get; set; }
        public Guid TransactionCategoryId { get; set; }
        public Guid TransactionStatusId { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public DateOnly TransactionDate { get; set; }
        [MaxLength(500)]
        public string? Remarks { get; set; }
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        [MaxLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime DateUpdated { get; set; }
        public bool IsActive { get; set; }
        public User? Owner { get; set; }
        public BusinessRecord? BusinessRecord { get; set; }
        public DropDownDetail? TransactionType { get; set; }
        public DropDownDetail? TransactionCategory { get; set; }
        public DropDownDetail? TransactionStatus { get; set; }
    }
}
