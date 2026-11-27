using MediatR;
using BusinessLedger.Application.MediaLibrary.Dtos;

namespace BusinessLedger.Application.MediaLibrary.Queries.GetAll
{
    public class GetAllMediaLibraryQuery : IRequest<IEnumerable<GetAllMediaLibraryDto>>
    {
    }
}
