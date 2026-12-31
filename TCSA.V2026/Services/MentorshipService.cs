using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models.Options;

namespace TCSA.V2026.Services;

public sealed record MentorshipPlan(string Name, int Cents, string Sessions, string PriceId, bool Featured = false)
{
    public string Price => (Cents / 100m).ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
    public bool Configured => PriceId.StartsWith("price_", StringComparison.Ordinal) && PriceId.Length > 6;
}

public sealed class MentorshipService(IDbContextFactory<ApplicationDbContext> factory,
    IStripeClient stripe, IOptions<StripeOptions> options)
{
    public MentorshipPlan[] Plans { get; } =
    [
        new("Starter", 2999, "2 sessions per month", options.Value.MentorshipStarterPriceId),
        new("Professional", 3999, "4 sessions per month", options.Value.MentorshipProfessionalPriceId, true),
        new("Elite", 10999, "Unlimited sessions", options.Value.MentorshipElitePriceId)
    ];

    private string ReturnUrl => $"{options.Value.BaseUrl.TrimEnd('/')}/mentorship";

    public async Task<string> CheckoutAsync(string userId, string name)
    {
        var plan = Plans.Single(p => p.Name == name && p.Configured);
        var price = await new PriceService(stripe).GetAsync(plan.PriceId);

        if (!price.Active || price.Currency != "usd" || price.UnitAmountDecimal != plan.Cents ||
            price.Recurring?.Interval != "month" || price.Recurring.IntervalCount != 1 ||
            price.Recurring.UsageType != "licensed")
        {
            throw new InvalidOperationException($"Invalid monthly price for {name}.");
        }

        await using var db = await factory.CreateDbContextAsync();
        var email = await db.Users.Where(u => u.Id == userId).Select(u => u.Email).SingleAsync();
        var customer = await StripeCustomerMap.GetAsync(db, stripe, userId, email, "mentorship");
        var subscriptions = new SubscriptionService(stripe);

        await foreach (var sub in subscriptions.ListAutoPagingAsync(new SubscriptionListOptions
        {
            Customer = customer
        }))
        {
            if ((sub.Metadata?.GetValueOrDefault("type") == "mentorship" ||
                 sub.Items.Data.Any(item => Plans.Any(p => p.Configured && p.PriceId == item.Price.Id))) &&
                sub.Status is not ("canceled" or "incomplete_expired"))
            {
                return await CreatePortalAsync(customer);
            }
        }

        var sessions = new SessionService(stripe);
        var open = new SessionListOptions { Customer = customer, Status = "open" };

        await foreach (var pending in sessions.ListAutoPagingAsync(open))
        {
            if (pending.Metadata?.GetValueOrDefault("type") != "mentorship")
            {
                continue;
            }

            if (pending.Metadata.GetValueOrDefault("price_id") == plan.PriceId)
            {
                return pending.Url;
            }

            await sessions.ExpireAsync(pending.Id);
        }

        var metadata = new Dictionary<string, string>
        {
            ["type"] = "mentorship",
            ["app_user_id"] = userId,
            ["plan"] = name,
            ["price_id"] = plan.PriceId
        };
        var session = await sessions.CreateAsync(new SessionCreateOptions
        {
            Customer = customer,
            Mode = "subscription",
            AllowPromotionCodes = true,
            Metadata = metadata,
            SubscriptionData = new SessionSubscriptionDataOptions { Metadata = metadata },
            LineItems = [new SessionLineItemOptions { Price = plan.PriceId, Quantity = 1 }],
            SuccessUrl = $"{ReturnUrl}?checkout=returned#plans",
            CancelUrl = $"{ReturnUrl}#plans"
        }, new RequestOptions
        {
            IdempotencyKey = $"mentor-{customer}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 10}"
        });

        return session.Url;
    }

    public async Task<string> PortalAsync(string userId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var customer = await db.UserStripe.Where(m => m.AppUserId == userId)
            .Select(m => m.StripeCustomerId).SingleOrDefaultAsync();

        if (string.IsNullOrEmpty(customer))
        {
            throw new InvalidOperationException("No Stripe customer found.");
        }

        return await CreatePortalAsync(customer);
    }

    private async Task<string> CreatePortalAsync(string customer)
    {
        var portal = await new Stripe.BillingPortal.SessionService(stripe).CreateAsync(
            new Stripe.BillingPortal.SessionCreateOptions { Customer = customer, ReturnUrl = $"{ReturnUrl}#plans" });

        return portal.Url;
    }
}
