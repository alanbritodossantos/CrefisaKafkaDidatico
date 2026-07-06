using CrefisaKafka.Application.Common.Abstractions;
using CrefisaKafka.Application.Common.Events;
using CrefisaKafka.Application.Common.Exceptions;

namespace CrefisaKafka.Application.LoanRequests;

public sealed class LoanRequestProcessingService
{
    private readonly ILoanRequestRepository _loanRequests;
    private readonly ILoanDecisionPolicy _decisionPolicy;
    private readonly IEventProcessingStore _eventProcessingStore;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public LoanRequestProcessingService(
        ILoanRequestRepository loanRequests,
        ILoanDecisionPolicy decisionPolicy,
        IEventProcessingStore eventProcessingStore,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _loanRequests = loanRequests;
        _decisionPolicy = decisionPolicy;
        _eventProcessingStore = eventProcessingStore;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task ProcessAsync(
        LoanRequestCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        var alreadyProcessed = await _eventProcessingStore.WasProcessedAsync(
            integrationEvent.MessageId,
            cancellationToken);

        if (alreadyProcessed)
        {
            return;
        }

        var loanRequest = await _loanRequests.GetByIdAsync(integrationEvent.LoanRequestId, cancellationToken)
            ?? throw new AppValidationException($"Solicitacao {integrationEvent.LoanRequestId} nao encontrada.");

        loanRequest.MarkInAnalysis();

        var decision = _decisionPolicy.Decide(loanRequest);
        loanRequest.ApplyDecision(decision, _clock.UtcNow);

        await _eventProcessingStore.MarkProcessedAsync(
            integrationEvent.MessageId,
            nameof(LoanRequestCreatedIntegrationEvent),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
