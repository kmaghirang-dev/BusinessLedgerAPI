using MediatR;

namespace BusinessLedger.Application.DropDownCategory.Commands.Create
{
    public class CreateDropDownCategoryCommand : IRequest<Guid>
    {
        public string Value { get; set; } = string.Empty;
        public Guid? ParentDropDownCategoryId { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }
}
