using BusinessLedger.Application.DropDownDetails.Dtos;

namespace BusinessLedger.Application.DropDownCategory.Dtos
{
    public class GetByIdDropDownCategoryDto
    {
        public Guid DropDownCategoryId { get; set; }
        public string Value { get; set; } = string.Empty;
        public Guid? ParentDropDownCategoryId { get; set; }
        public List<GetAllDropDownDetailsDto> DropDownDetails { get; set; } = new List<GetAllDropDownDetailsDto>();
    }
}
