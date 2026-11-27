using MediatR;
using BusinessLedger.Application.DropDownDetails.Dtos;

namespace BusinessLedger.Application.DropDownDetails.Queries.GetAllByCategoryValue
{
    public class GetDropDownDetailsByCategoryValueQuery(string value) : IRequest<IEnumerable<GetAllDropDownDetailsDto>>
    {
        public string Value { get; } = value;
    }
}
