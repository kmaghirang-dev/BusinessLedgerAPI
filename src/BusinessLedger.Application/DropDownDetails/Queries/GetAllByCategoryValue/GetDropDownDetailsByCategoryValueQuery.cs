using MediatR;
using BusinessLedger.Application.DropDownDetails.Dtos;

namespace BusinessLedger.Application.DropDownDetails.Queries.GetAllByCategoryValue
{
    public class GetDropDownDetailsByCategoryValueQuery(string value) : IRequest<IEnumerable<GetAllDropDownDetailsDto>>
    {
        public string Value { get; } = value;
        // Dependent dropdowns: only the details under this parent detail (e.g. the categories of one transaction type).
        public Guid? ParentDropDownDetailId { get; set; }
    }
}
