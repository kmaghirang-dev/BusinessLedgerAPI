using MediatR;
using BusinessLedger.Application.DropDownCategory.Dtos;

namespace BusinessLedger.Application.DropDownCategory.Queries.GetAll
{
    public class GetAllDropDownCategoryQuery : IRequest<IEnumerable<GetAllDropDownCategoryDto>>
    {
    }
}
