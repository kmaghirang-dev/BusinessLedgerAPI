using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLedger.Application.Reports.Queries.GetLedgerReport;

namespace BusinessLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/reports")]
    public class ReportsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("ledger")]
        public async Task<IActionResult> GetLedgerReport([FromQuery] GetLedgerReportQuery query)
        {
            return Ok(await mediator.Send(query));
        }
    }
}
