namespace Stokvel.Api.Services
{
    public decimal CalculateTotalContributions(IEnumerable<decimal> contributionAmounts)
    {
        ArgumentNullException.ThrowIfNull(contributionAmounts);

        return contributionAmounts.Sum();
    }
}