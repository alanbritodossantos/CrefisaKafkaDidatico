using System.Text.Json;
using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Application.Common.Events;
using CrefisaKafka.Application.Common.Exceptions;
using CrefisaKafka.Application.Common.Json;
using CrefisaKafka.Domain.LoanRequests;

namespace CrefisaKafka.Application.LoanRequests;

public sealed class LoanRequestAppService
{
    private readonly ILoanRequestRepository _loanRequests;
    private readonly IIdempotencyStore _idempotencyStore;
    private readonly IOutbox _outbox;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public LoanRequestAppService(
        ILoanRequestRepository loanRequests,
        IIdempotencyStore idempotencyStore,
        IOutbox outbox,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _loanRequests = loanRequests;
        _idempotencyStore = idempotencyStore;
        _outbox = outbox;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<LoanRequestCreatedResult> CreateAsync(
        CreateLoanRequestCommand command,
        string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var normalizedKey = NormalizeIdempotencyKey(idempotencyKey);
        var requestHash = RequestFingerprint.Create(command);

        var savedResponse = await _idempotencyStore.FindAsync(normalizedKey, cancellationToken);
        if (savedResponse is not null)
        {
            if (!string.Equals(savedResponse.RequestHash, requestHash, StringComparison.Ordinal))
            {
                throw new AppConflictException(
                    "Essa Idempotency-Key ja foi usada com outro corpo. Gere uma nova chave para uma nova solicitacao.");
            }

            var loanRequest = JsonSerializer.Deserialize<LoanRequestDto>(savedResponse.ResponseJson, JsonDefaults.Options)
                ?? throw new AppValidationException("Nao foi possivel ler a resposta salva para essa chave idempotente.");

            return new LoanRequestCreatedResult(loanRequest, ReusedFromIdempotency: true);
        }

        var now = _clock.UtcNow;
        var loan = CreateDomainLoanRequest(command, normalizedKey, now);

        await _loanRequests.AddAsync(loan, cancellationToken);

        var integrationEvent = new LoanRequestCreatedIntegrationEvent(
            Guid.NewGuid(),
            now,
            loan.Id,
            loan.CustomerName,
            loan.Document,
            loan.MonthlyIncome,
            loan.RequestedAmount,
            loan.Installments,
            loan.IdempotencyKey);

        await _outbox.AddAsync(integrationEvent, loan.Id, cancellationToken);

        var dto = LoanRequestDto.FromDomain(loan);
        var responseJson = JsonSerializer.Serialize(dto, JsonDefaults.Options);

        await _idempotencyStore.SaveAsync(normalizedKey, requestHash, responseJson, StatusCodes.Created, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new LoanRequestCreatedResult(dto, ReusedFromIdempotency: false);
    }

    public async Task<LoanRequestDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var loan = await _loanRequests.GetByIdAsync(id, cancellationToken);
        return loan is null ? null : LoanRequestDto.FromDomain(loan);
    }

    public async Task<IReadOnlyList<LoanRequestDto>> ListLatestAsync(int take, CancellationToken cancellationToken)
    {
        var safeTake = Math.Clamp(take, 1, 100);
        var loans = await _loanRequests.ListLatestAsync(safeTake, cancellationToken);

        return loans.Select(LoanRequestDto.FromDomain).ToList();
    }

    private static string NormalizeIdempotencyKey(string? idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new AppValidationException(
                "Envie o header Idempotency-Key. Exemplo: 3f6a8d6e-3f50-4f2a-8a15-1b9deff8a001.");
        }

        return idempotencyKey.Trim();
    }

    private static LoanRequest CreateDomainLoanRequest(
        CreateLoanRequestCommand command,
        string idempotencyKey,
        DateTimeOffset now)
    {
        try
        {
            return LoanRequest.Create(
                Guid.NewGuid(),
                command.CustomerName,
                command.Document,
                command.MonthlyIncome,
                command.RequestedAmount,
                command.Installments,
                idempotencyKey,
                now);
        }
        catch (ArgumentException exception)
        {
            throw new AppValidationException(exception.Message);
        }
    }

    private static class StatusCodes
    {
        public const int Created = 201;
    }
}
