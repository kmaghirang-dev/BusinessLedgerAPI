using MediatR;
using BusinessLedger.Application.DropDownCategory.Dtos;

namespace BusinessLedger.Application.DropDownCategory.Queries.GetById
{
    public class GetByIdDropDownCategoryQuery(Guid id) : IRequest<GetByIdDropDownCategoryDto?>
    {
        public Guid Id { get; } = id;   
    }
}
