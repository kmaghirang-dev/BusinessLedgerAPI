using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using BusinessLedger.Application.BusinessRecords.Dtos;
using BusinessLedger.Application.Common;
using BusinessLedger.Application.Reports;
using BusinessLedger.Domain.Interfaces;
using BusinessLedger.Domain.Models;
using BusinessLedger.Domain.Repositories;

namespace BusinessLedger.Application.BusinessRecords.Queries.GetAllPaginated
{
    public class GetAllPaginatedBusinessRecordsQueryHandler(
        ILogger<GetAllPaginatedBusinessRecordsQueryHandler> logger,
        IMapper mapper,
        IBusinessRecordsRepository repository,
        ITransactionsRepository transactionsRepository,
        ILedgerAuthorizationService ledgerAuthorizationService) : IRequestHandler<GetAllPaginatedBusinessRecordsQuery, PagedResult<GetAllBusinessRecordsDto>>
    {
        public async Task<PagedResult<GetAllBusinessRecordsDto>> Handle(GetAllPaginatedBusinessRecordsQuery request, CancellationToken cancellationToken)
        {
            var ownerId = ledgerAuthorizationService.GetOwnerScope(request.OwnerId);

            var (data, totalCount) = await repository.GetAllMatchingAsync(
                ownerId,
                request.BusinessCategoryId,
                request.IncludeInactive,
                request.SearchPhrase?.ToLower(),
                request.PageSize,
                request.PageNumber,
                request.SortBy,
                request.SortDirection);

            var items = mapper.Map<List<GetAllBusinessRecordsDto>>(data);

            if (items.Count > 0)
            {
                var aggregates = (await transactionsRepository.GetAggregatesAsync(new TransactionFilter
                {
                    OwnerId = ownerId,
                    BusinessRecordIds = items.Select(x => x.BusinessRecordId).ToList(),
                    IncludeInactiveRecords = true
                })).ToList();

                foreach (var item in items)
                {
                    var summary = LedgerTotals.Summarize(aggregates.Where(x => x.BusinessRecordId == item.BusinessRecordId));
                    item.MoneyIn = summary.MoneyIn;
                    item.MoneyOut = summary.MoneyOut;
                    item.NetIncome = summary.NetIncome;
                    item.Outstanding = summary.Outstanding;
                    item.TransactionCount = summary.TransactionCount;
                }
            }

            return new PagedResult<GetAllBusinessRecordsDto>(items, totalCount, request.PageSize, request.PageNumber);
        }
    }
}
