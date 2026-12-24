using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Stripe;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Options;
using TCSA.V2026.Services;

namespace TCSA.V2026.UnitTests;

public class CoffeeSubscriberServiceTests
{
    [Test]
    public async Task Ads_RefreshAfterCheckoutAndCachePerUser()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHybridCache();
        var database = Guid.NewGuid().ToString();
        services.AddDbContextFactory<ApplicationDbContext>(o => o.UseInMemoryDatabase(database));
        await using var provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        db.UserStripe.Add(new UserStripe { AppUserId = "supporter", StripeCustomerId = "cus_supporter" });
        await db.SaveChangesAsync();

        var stripe = new Mock<IStripeClient>(MockBehavior.Strict);
        stripe.SetupSequence(x => x.RequestAsync<StripeList<Subscription>>(
                It.IsAny<HttpMethod>(), It.IsAny<string>(),
                It.Is<SubscriptionListOptions>(o => o.Price == "price_coffee" &&
                    o.Customer == "cus_supporter" && o.Status == "active"),
                It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StripeList<Subscription> { Data = [] })
            .ReturnsAsync(new StripeList<Subscription> { Data = [new Subscription { Status = "active" }] });

        var service = new CoffeeSubscriberService(factory, stripe.Object,
            Options.Create(new StripeOptions { MonthlyCoffeePriceId = "price_coffee" }),
            provider.GetRequiredService<HybridCache>(), NullLogger<CoffeeSubscriberService>.Instance);

        Assert.That(await service.ShouldHideAdsAsync("supporter", false), Is.False);
        Assert.That(await service.ShouldHideAdsAsync("supporter", true), Is.True);
        Assert.That(await service.ShouldHideAdsAsync("supporter", false), Is.True);
        Assert.That(await service.ShouldHideAdsAsync("other", false), Is.False);
        Assert.That(stripe.Invocations.Count, Is.EqualTo(2));
    }
}
