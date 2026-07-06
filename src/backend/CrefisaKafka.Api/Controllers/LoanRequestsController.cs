using CrefisaKafka.Application.LoanRequests;
using Microsoft.AspNetCore.Mvc;

namespace CrefisaKafka.Api.Controllers;

[ApiController]
[Route("api/loan-requests")]
public sealed class LoanRequestsController : ControllerBase
{
    private readonly LoanRequestAppService _loanRequestAppService;

    public LoanRequestsController(LoanRequestAppService loanRequestAppService)
    {
        _loanRequestAppService = loanRequestAppService;
    }

    [HttpPost]
    public async Task<ActionResult<LoanRequestCreatedResult>> Create(
        [FromBody] CreateLoanRequestCommand command,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var result = await _loanRequestAppService.CreateAsync(command, idempotencyKey, cancellationToken);

        if (result.ReusedFromIdempotency)
        {
            return Ok(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.LoanRequest.Id },
            result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanRequestDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _loanRequestAppService.GetByIdAsync(id, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoanRequestDto>>> ListLatest(
        [FromQuery] int take,
        CancellationToken cancellationToken)
    {
        var result = await _loanRequestAppService.ListLatestAsync(take == 0 ? 20 : take, cancellationToken);

        return Ok(result);
    }
}
