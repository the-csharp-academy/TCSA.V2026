using Microsoft.EntityFrameworkCore;
using Stripe;
using TCSA.V2026.Data;
using TCSA.V2026.Data.Enums;
using TCSA.V2026.Data.Models;

namespace TCSA.V2026.Services;

internal static class StripeCustomerMap
{
    public static async Task<string> GetAsync(ApplicationDbContext db, IStripeClient stripe,
        string appUserId, string? email, string purpose)
    {
        var map = await db.UserStripe.SingleOrDefaultAsync(x => x.AppUserId == appUserId);

        if (!string.IsNullOrWhiteSpace(map?.StripeCustomerId))
        {
            return map.StripeCustomerId;
        }

        if (map is null)
        {
            map = new UserStripe { AppUserId = appUserId, Status = AccountabilityStatus.Pending };
            db.UserStripe.Add(map);
        }

        var customer = await new CustomerService(stripe).CreateAsync(new CustomerCreateOptions
        {
            Email = email,
            Metadata = new() { ["app_user_id"] = appUserId, ["purpose"] = purpose }
        }, new RequestOptions { IdempotencyKey = $"tcsa-customer-{appUserId}" });

        map.StripeCustomerId = customer.Id;
        map.UpdatedUtc = DateTime.UtcNow;
        await db.SaveChangesAsync();

        return customer.Id;
    }
}
