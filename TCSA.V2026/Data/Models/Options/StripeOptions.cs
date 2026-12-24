namespace TCSA.V2026.Data.Models.Options;

public sealed class StripeOptions
{
    public string MonthlyCoffeePriceId { get; set; } = "price_1Uq1u7A05CEaFQrn7zVlk7tS";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string WebhookSigningSecret { get; set; } = string.Empty;
}
