using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Stripe;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Options;
using TCSA.V2026.Services;

namespace TCSA.V2026.UnitTests;

public class AdminDonationServiceTests
{
    [TestCase(true)]
    [TestCase(false)]
    public async Task Report_KeepsPaidHistoryWhenStripeUnavailable(bool available)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var factory = new Mock<IDbContextFactory<ApplicationDbContext>>();
        factory.Setup(x => x.CreateDbContextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new ApplicationDbContext(options));

        await using var db = new ApplicationDbContext(options);
        var now = DateTime.UtcNow;
        db.UserDonations.AddRange(
            new UserDonation { Id = 1, StripeCheckoutSessionId = "cs_start", PaidUtc = now, AmountCents = 199 },
            new UserDonation { Id = 2, StripeCheckoutSessionId = "in_renew", PaidUtc = now, AmountCents = 199 },
            new UserDonation { Id = 3, StripeCheckoutSessionId = "cs_unpaid", AmountCents = 5000 },
            new UserDonation { Id = 4, StripeCheckoutSessionId = "cs_once", StripePaymentIntentId = "pi_1", PaidUtc = now, AmountCents = 500 });
        await db.SaveChangesAsync();

        var stripe = new Mock<IStripeClient>(MockBehavior.Strict);
        var request = stripe.Setup(x => x.RequestAsync<StripeList<Subscription>>(
            It.IsAny<HttpMethod>(), It.IsAny<string>(),
            It.Is<SubscriptionListOptions>(o => o.Price == "price_coffee" && o.Status == "all"),
            It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()));

        if (available)
        {
            request.ReturnsAsync(new StripeList<Subscription>
            {
                Data = [new Subscription { Id = "sub_1", Status = "canceled", Metadata = new() { ["contribution_id"] = "1" } }]
            });
        }
        else
        {
            request.ThrowsAsync(new StripeException("Unavailable"));
        }

        var service = new AdminDonationService(factory.Object, stripe.Object,
            Options.Create(new StripeOptions { MonthlyCoffeePriceId = "price_coffee" }),
            NullLogger<AdminDonationService>.Instance);
        var report = await service.LoadAsync();

        Assert.That(report.PaidCount, Is.EqualTo(3));
        Assert.That(report.TotalUsd, Is.EqualTo(8.98m));
        Assert.That(report.Contributions.Single(x => x.Id == 2).Type, Is.EqualTo("Renewal"));
        Assert.That(report.Contributions.Single(x => x.Id == 4).Type, Is.EqualTo("One-time"));
        Assert.That(report.Contributions.Single(x => x.Id == 1).Type, Is.EqualTo(available ? "Monthly" : "Unknown"));
        Assert.That(report.Subscriptions?.Single().Status, Is.EqualTo(available ? "canceled" : null));
    }
}
