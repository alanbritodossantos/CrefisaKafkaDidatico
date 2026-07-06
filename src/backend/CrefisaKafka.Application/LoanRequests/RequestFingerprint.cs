using System.Security.Cryptography;
using System.Text.Json;
using CrefisaKafka.Application.Common.Json;

namespace CrefisaKafka.Application.LoanRequests;

internal static class RequestFingerprint
{
    public static string Create(CreateLoanRequestCommand command)
    {
        var normalized = new
        {
            CustomerName = command.CustomerName.Trim().ToUpperInvariant(),
            Document = OnlyDigits(command.Document),
            command.MonthlyIncome,
            command.RequestedAmount,
            command.Installments
        };

        var bytes = JsonSerializer.SerializeToUtf8Bytes(normalized, JsonDefaults.Options);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }

    private static string OnlyDigits(string value)
    {
        return new string(value.Where(char.IsDigit).ToArray());
    }
}
