using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLedger.Application.BusinessRecords.Commands.Create;
using BusinessLedger.Application.BusinessRecords.Commands.Delete;
using BusinessLedger.Application.BusinessRecords.Commands.Toggle;
using BusinessLedger.Application.BusinessRecords.Commands.Update;
using BusinessLedger.Application.BusinessRecords.Queries.GetAll;
using BusinessLedger.Application.BusinessRecords.Queries.GetAllPaginated;
using BusinessLedger.Application.BusinessRecords.Queries.GetById;

namespace BusinessLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/business-records")]
    public class BusinessRecordsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetAllBusinessRecordsQuery query)
        {
            return Ok(await mediator.Send(query));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromQuery] GetAllPaginatedBusinessRecordsQuery query)
        {
            return Ok(await mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            return Ok(await mediator.Send(new GetByIdBusinessRecordQuery(id)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBusinessRecordCommand command)
        {
            var id = await mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute]Guid id, UpdateBusinessRecordCommand command)
        {
            command.BusinessRecordId = id;
            await mediator.Send(command);
            return NoContent();
        }

        [HttpPatch("toggle/{id}")]
        public async Task<IActionResult> Toggle([FromRoute]Guid id, ToggleBusinessRecordCommand command)
        {
            command.BusinessRecordId = id;
            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            await mediator.Send(new DeleteBusinessRecordCommand(id));
            return NoContent();
        }
    }
}
