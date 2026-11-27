using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.MediaLibrary.Dtos;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.MediaLibrary.Queries.GetAll
{
    public class GetAllMediaLibraryQueryHandler(ILogger<GetAllMediaLibraryQueryHandler> logger, IMapper mapper, IMediaLibraryRepository repository) : IRequestHandler<GetAllMediaLibraryQuery, IEnumerable<GetAllMediaLibraryDto>>
    {
        public async Task<IEnumerable<GetAllMediaLibraryDto>> Handle(GetAllMediaLibraryQuery request, CancellationToken cancellationToken)
        {
            var data = await repository.GetAllAsync();
            data = data.Where(x => x.IsActive);
            return mapper.Map<IEnumerable<GetAllMediaLibraryDto>>(data);
        }
    }
}
