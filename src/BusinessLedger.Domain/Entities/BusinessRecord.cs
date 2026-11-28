using System.ComponentModel.DataAnnotations;

namespace BusinessLedger.Domain.Entities
{
    public class BusinessRecord
    {
        [Key]
        public Guid BusinessRecordId { get; set; }
        [MaxLength(450)]
        public string OwnerId { get; set; } = string.Empty;
        public Guid BusinessCategoryId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? Details { get; set; }
        [MaxLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        [MaxLength(100)]
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime DateUpdated { get; set; }
        public bool IsActive { get; set; }
        public User? Owner { get; set; }
        public DropDownDetail? BusinessCategory { get; set; }
        public List<Transaction>? Transactions { get; set; }
    }
}
