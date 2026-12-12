namespace TCSA.V2026.Services.Belts;

public sealed record BeltNotification(
    string UserId, string? DiscordAlias, string Email, string FirstName, string? DisplayName);

