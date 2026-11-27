using MediatR;
using BusinessLedger.Application.MediaLibrary.Dtos;

namespace BusinessLedger.Application.MediaLibrary.Queries.GetById
{
    public class GetByIdMediaLibraryQuery(Guid id) : IRequest<GetByIdMediaLibraryDto>
    {
        public Guid Id { get; } = id;
    }
}
