using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BusinessLedger.Application.Transactions.Commands.Create;
using BusinessLedger.Application.Transactions.Commands.Delete;
using BusinessLedger.Application.Transactions.Commands.Update;
using BusinessLedger.Application.Transactions.Queries.GetAllPaginated;
using BusinessLedger.Application.Transactions.Queries.GetById;

namespace BusinessLedger.API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/transactions")]
    public class TransactionsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromQuery] GetAllPaginatedTransactionsQuery query)
        {
            return Ok(await mediator.Send(query));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            return Ok(await mediator.Send(new GetByIdTransactionQuery(id)));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTransactionCommand command)
        {
            var id = await mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, null);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> Update([FromRoute]Guid id, UpdateTransactionCommand command)
        {
            command.TransactionId = id;
            await mediator.Send(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]Guid id)
        {
            await mediator.Send(new DeleteTransactionCommand(id));
            return NoContent();
        }
    }
}
