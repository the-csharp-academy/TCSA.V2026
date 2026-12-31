namespace TCSA.V2026.Data.Models.Options;

public sealed class StripeOptions
{
    public string MentorshipStarterPriceId { get; set; } = "price_1UsbbnA05CEaFQrnYNNX2fWG";
    public string MentorshipProfessionalPriceId { get; set; } = "price_1UsbcLA05CEaFQrn4fqk4oXS";
    public string MentorshipElitePriceId { get; set; } = "price_1UsbgtA05CEaFQrnW8O7mgwP";
    public string MonthlyCoffeePriceId { get; set; } = "price_1Uq1u7A05CEaFQrn7zVlk7tS";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string WebhookSigningSecret { get; set; } = string.Empty;
}
