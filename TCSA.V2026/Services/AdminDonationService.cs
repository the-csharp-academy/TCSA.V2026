using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models.Options;
using TCSA.V2026.Helpers;

namespace TCSA.V2026.Services;

public sealed record ContributionRow(int Id, string User, DateTime Date, decimal Amount,
    string Currency, string Status, string Type);

public sealed record CoffeeSubscription(string User, string Status, DateTime Started,
    DateTime? CancelAt, string StripeId);

public sealed record DonationReport(List<ContributionRow> Contributions, List<CoffeeSubscription>? Subscriptions)
{
    public int PaidCount => Contributions.Count(x => x.Status == "Paid");
    public decimal TotalUsd => Contributions.Where(x => x.Status == "Paid" && x.Currency == "USD").Sum(x => x.Amount);
}

public sealed class AdminDonationService(IDbContextFactory<ApplicationDbContext> factory,
    IStripeClient stripe, IOptions<StripeOptions> options, ILogger<AdminDonationService> logger)
{
    public async Task<DonationReport> LoadAsync()
    {
        await using var db = await factory.CreateDbContextAsync();

        var donationsQuery =
            from donation in db.UserDonations.AsNoTracking()
            join user in db.Users on donation.AppUserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            orderby donation.PaidUtc ?? donation.CreatedUtc descending, donation.Id descending
            select new
            {
                donation.Id, donation.CreatedUtc, donation.PaidUtc, donation.AmountCents,
                donation.Currency, donation.Status, donation.StripeCheckoutSessionId, donation.StripePaymentIntentId,
                user.DisplayName, user.UserName
            };

        var donations = await donationsQuery.ToListAsync();
        var names = donations.ToDictionary(d => d.Id,
            d => UserDisplayNameHelper.GetDisplayName(d.DisplayName, d.UserName));

        var monthlyIds = new HashSet<int>();
        List<CoffeeSubscription>? subscriptions = [];

        try
        {
            var request = new SubscriptionListOptions
            {
                Price = options.Value.MonthlyCoffeePriceId,
                Status = "all",
                Limit = 100,
                Expand = ["data.customer"]
            };

            var service = new SubscriptionService(stripe);

            await foreach (var subscription in service.ListAutoPagingAsync(request))
            {
                var user = subscription.Customer?.Email ?? subscription.CustomerId;

                if (int.TryParse(subscription.Metadata?.GetValueOrDefault("contribution_id"), out var id)
                    && names.TryGetValue(id, out var name))
                {
                    monthlyIds.Add(id);
                    user = name;
                }

                subscriptions.Add(new CoffeeSubscription(user, subscription.Status, subscription.Created,
                    subscription.CancelAt, subscription.Id));
            }
        }
        catch (StripeException ex)
        {
            logger.LogWarning(ex, "Could not load coffee subscriptions from Stripe");
            subscriptions = null;
        }

        var contributions = new List<ContributionRow>();

        foreach (var donation in donations)
        {
            // Renewal rows store an invoice ID instead of a Checkout session ID.
            var type = "Unknown";

            if (donation.StripeCheckoutSessionId.StartsWith("in_", StringComparison.Ordinal))
            {
                type = "Renewal";
            }
            else if (monthlyIds.Contains(donation.Id))
            {
                type = "Monthly";
            }
            else if (!string.IsNullOrEmpty(donation.StripePaymentIntentId))
            {
                type = "One-time";
            }

            var status = donation.PaidUtc.HasValue ? "Paid" : donation.Status.ToString();
            contributions.Add(new ContributionRow(donation.Id, names[donation.Id],
                donation.PaidUtc ?? donation.CreatedUtc, donation.AmountCents / 100m,
                donation.Currency.ToUpperInvariant(), status, type));
        }

        return new DonationReport(contributions, subscriptions);
    }
}
