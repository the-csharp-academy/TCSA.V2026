using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using Stripe;
using Stripe.Checkout;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Options;
using TCSA.V2026.Services;

namespace TCSA.V2026.UnitTests;

public class MentorshipServiceTests
{
    [TestCase(2999)]
    [TestCase(3000)]
    public async Task CheckoutChecksMonthlyPriceAndAllowsPromotions(int amount)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString(), db => db.EnableNullChecks(false)).Options;
        var factory = new Mock<IDbContextFactory<ApplicationDbContext>>();
        factory.Setup(f => f.CreateDbContextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new ApplicationDbContext(options));

        await using (var db = new ApplicationDbContext(options))
        {
            db.Users.Add(new ApplicationUser { Id = "student", Email = "student@example.com" });
            db.UserStripe.Add(new UserStripe { AppUserId = "student", StripeCustomerId = "cus_test" });
            await db.SaveChangesAsync();
        }

        var stripe = new Mock<IStripeClient>(MockBehavior.Strict);
        stripe.Setup(s => s.RequestAsync<Price>(HttpMethod.Get, It.IsAny<string>(), It.IsAny<BaseOptions>(),
            It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>())).ReturnsAsync(new Price
            {
                Active = true, UnitAmountDecimal = amount, Currency = "usd",
                Recurring = new PriceRecurring { Interval = "month", IntervalCount = 1, UsageType = "licensed" }
            });
        stripe.Setup(s => s.RequestAsync<StripeList<Subscription>>(HttpMethod.Get, It.IsAny<string>(),
            It.IsAny<BaseOptions>(), It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StripeList<Subscription> { Data = [] });
        stripe.Setup(s => s.RequestAsync<StripeList<Session>>(HttpMethod.Get, It.IsAny<string>(),
            It.IsAny<BaseOptions>(), It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new StripeList<Session> { Data = [] });
        stripe.Setup(s => s.RequestAsync<Session>(HttpMethod.Post, It.IsAny<string>(),
            It.Is<SessionCreateOptions>(o => o.Mode == "subscription" && o.Customer == "cus_test" &&
                o.AllowPromotionCodes == true && o.SubscriptionData.Metadata["app_user_id"] == "student" &&
                o.LineItems.Single().Price == "price_starter"), It.IsAny<RequestOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Session { Url = "https://checkout.stripe.com/test" });

        var service = new MentorshipService(factory.Object, stripe.Object, Options.Create(new StripeOptions
        {
            MentorshipStarterPriceId = "price_starter", BaseUrl = "https://example.com"
        }));

        if (amount != 2999)
        {
            Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckoutAsync("student", "Starter"));

            return;
        }

        var url = await service.CheckoutAsync("student", "Starter");
        Assert.That(url, Is.EqualTo("https://checkout.stripe.com/test"));
    }
}
