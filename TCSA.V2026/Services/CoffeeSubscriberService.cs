using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;
using Stripe;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models.Options;

namespace TCSA.V2026.Services;

public sealed class CoffeeSubscriberService(
    IDbContextFactory<ApplicationDbContext> factory,
    IStripeClient stripe,
    IOptions<StripeOptions> options,
    HybridCache cache,
    ILogger<CoffeeSubscriberService> logger)
{
    public async Task<bool> ShouldHideAdsAsync(string userId, bool returningFromCheckout)
    {
        var price = options.Value.MonthlyCoffeePriceId;
        var key = $"coffee:active:{price}:{userId}";

        try
        {
            if (returningFromCheckout)
            {
                await cache.RemoveAsync(key);
            }

            return await cache.GetOrCreateAsync<bool>(key, async token =>
            {
                await using var db = await factory.CreateDbContextAsync(token);
                var customerId = await db.UserStripe
                    .Where(user => user.AppUserId == userId)
                    .Select(user => user.StripeCustomerId)
                    .FirstOrDefaultAsync(token);

                if (string.IsNullOrWhiteSpace(customerId))
                {
                    return false;
                }

                var service = new SubscriptionService(stripe);
                var subscriptions = await service.ListAsync(new SubscriptionListOptions
                {
                    Customer = customerId,
                    Price = price,
                    Status = "active",
                    Limit = 1
                }, cancellationToken: token);

                return subscriptions.Data.Count > 0;
            }, new HybridCacheEntryOptions { Expiration = TimeSpan.FromMinutes(5) });
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not check coffee subscription. Suppressing ads for this visit.");

            return true;
        }
    }
}
