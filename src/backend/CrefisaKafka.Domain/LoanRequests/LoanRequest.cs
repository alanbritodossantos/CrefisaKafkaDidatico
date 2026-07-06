namespace CrefisaKafka.Domain.LoanRequests;

public sealed class LoanRequest
{
    private LoanRequest()
    {
    }

    private LoanRequest(
        Guid id,
        string customerName,
        string document,
        decimal monthlyIncome,
        decimal requestedAmount,
        int installments,
        string idempotencyKey,
        DateTimeOffset createdAt)
    {
        Id = id;
        CustomerName = customerName;
        Document = document;
        MonthlyIncome = monthlyIncome;
        RequestedAmount = requestedAmount;
        Installments = installments;
        IdempotencyKey = idempotencyKey;
        CreatedAt = createdAt;
        Status = LoanRequestStatus.Received;
    }

    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string Document { get; private set; } = string.Empty;
    public decimal MonthlyIncome { get; private set; }
    public decimal RequestedAmount { get; private set; }
    public int Installments { get; private set; }
    public LoanRequestStatus Status { get; private set; }
    public string? DecisionReason { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? DecidedAt { get; private set; }

    public decimal InstallmentValue => Math.Round(RequestedAmount / Installments, 2);

    public static LoanRequest Create(
        Guid id,
        string customerName,
        string document,
        decimal monthlyIncome,
        decimal requestedAmount,
        int installments,
        string idempotencyKey,
        DateTimeOffset createdAt)
    {
        var normalizedName = customerName.Trim();
        var normalizedDocument = OnlyDigits(document);
        var normalizedIdempotencyKey = idempotencyKey.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            throw new ArgumentException("Informe o nome do cliente.", nameof(customerName));
        }

        if (normalizedDocument.Length != 11)
        {
            throw new ArgumentException("Informe um CPF didatico com 11 digitos.", nameof(document));
        }

        if (monthlyIncome <= 0)
        {
            throw new ArgumentException("A renda mensal precisa ser maior que zero.", nameof(monthlyIncome));
        }

        if (requestedAmount <= 0)
        {
            throw new ArgumentException("O valor solicitado precisa ser maior que zero.", nameof(requestedAmount));
        }

        if (installments is < 1 or > 84)
        {
            throw new ArgumentException("A quantidade de parcelas deve ficar entre 1 e 84.", nameof(installments));
        }

        if (string.IsNullOrWhiteSpace(normalizedIdempotencyKey))
        {
            throw new ArgumentException("A chave de idempotencia e obrigatoria.", nameof(idempotencyKey));
        }

        return new LoanRequest(
            id,
            normalizedName,
            normalizedDocument,
            monthlyIncome,
            requestedAmount,
            installments,
            normalizedIdempotencyKey,
            createdAt);
    }

    public void MarkInAnalysis()
    {
        if (Status is LoanRequestStatus.Approved or LoanRequestStatus.Rejected)
        {
            return;
        }

        Status = LoanRequestStatus.InAnalysis;
    }

    public void ApplyDecision(LoanDecision decision, DateTimeOffset decidedAt)
    {
        Status = decision.Approved ? LoanRequestStatus.Approved : LoanRequestStatus.Rejected;
        DecisionReason = decision.Reason;
        DecidedAt = decidedAt;
    }

    private static string OnlyDigits(string value)
    {
        return new string(value.Where(char.IsDigit).ToArray());
    }
}
