namespace Stokvel.Api.Services;

public interface IContributionService
{
    decimal CalculateTotalContributions(IEnumerable<decimal> contributionAmounts);
}
