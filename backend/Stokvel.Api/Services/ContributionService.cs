namespace Stokvel.Api.Services
{
    public class ContributionService : IContributionService
    {
        public decimal CalculateTotalContributions(IEnumerable<decimal> contributionAmounts)
        {
            ArgumentNullException.ThrowIfNull(contributionAmounts);

            return contributionAmounts.Sum();
        }
    }
}