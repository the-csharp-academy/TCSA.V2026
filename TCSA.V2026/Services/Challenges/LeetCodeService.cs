using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;
using TCSA.V2026.Data;
using TCSA.V2026.Data.DTOs.Challenges;
using TCSA.V2026.Data.Models;
using TCSA.V2026.Data.Models.Responses;
using TCSA.V2026.Helpers.Constants;

namespace TCSA.V2026.Services.Challenges;

public class LeetCodeService : IChallengePlatformService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;
    private readonly HttpClient _httpClient;

    public LeetCodeService(IDbContextFactory<ApplicationDbContext> factory, IHttpClientFactory httpClientFactory)
    {
        _factory = factory;
        _httpClient = httpClientFactory.CreateClient();
    }

    public async Task MarkChallengeAsCompleted(MarkChallengeCompletedRequest request)
    {
        using (var context = _factory.CreateDbContext())
        {
            var completedAt = DateTime.UtcNow;
            var project = context.UserChallenges.Add(new UserChallenge
            {
                UserId = request.UserId,
                ChallengeId = request.ChallengeId,
                CompletedAt = completedAt
            });

            var user = await context.AspNetUsers
                .Where(x => x.Id == request.UserId)
                .FirstOrDefaultAsync();

            var challenge = await context.Challenges
                .Where(c => c.Id == request.ChallengeId)
                .FirstOrDefaultAsync();

            user.ExperiencePoints += challenge.ExperiencePoints;

            context.UserActivity.Add(new AppUserActivity
            {
                AppUserId = request.UserId,
                ChallengeId = request.ChallengeId,
                ProjectId = 0,
                DateSubmitted = completedAt,
                ActivityType = ActivityType.ChallengeCompleted
            });

            await context.SaveChangesAsync();
        }
    }

    public async Task<Result> SyncChallenge(SyncChallengeRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.PlatformCredentials.LeetCodeUsername;

        if (username == null)
        {
            return Result.Failure(new Error("LeetCode.AccountNotIntegrated", "You haven't integrated your LeetCode account yet. Go to your profile and add your LeetCode username."));
        }

        if (!ChallengePlatformConstants.LeetCode.AcceptedLanguages.TryGetValue(request.Category, out var acceptedLanguages))
        {
            return Result.Failure(new Error("LeetCode.UnsupportedCategory", $"Challenges in the '{request.Category}' category can't be synced with LeetCode."));
        }

        var apiRequest = new
        {
            query = ChallengePlatformConstants.LeetCode.Queries.GetRecentSubmissions,
            variables = new
            {
                username
            }
        };

        var response = await _httpClient.PostAsJsonAsync(
            ChallengePlatformConstants.LeetCode.GraphQLEndpoint,
            apiRequest,
            cancellationToken
        );

        if (response.StatusCode != HttpStatusCode.OK)
        {
            return Result.Failure(new Error("LeetCode.ApiUnavailable", "Failed to connect to LeetCode API. Please try again later."));
        }

        string jsonResponse = await response.Content.ReadAsStringAsync(cancellationToken);

        GraphQLResponse<RecentSubmissionResult>? apiResponse = JsonSerializer
            .Deserialize<GraphQLResponse<RecentSubmissionResult>>(
                jsonResponse,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

        if (apiResponse?.Data == null || apiResponse.Errors?.Count > 0)
        {
            return Result.Failure(new Error("LeetCode.SubmissionsUnavailable", "Failed to retrieve your recent submissions from LeetCode. Contact support if the issue persists."));
        }

        var submissions = apiResponse.Data.RecentAcSubmissionList
            .Where(s => s.TitleSlug == request.ExternalId && s.StatusDisplay == "Accepted")
            .ToList();

        if (submissions.Count == 0)
        {
            return Result.Failure(new Error("LeetCode.ChallengeNotCompleted", "You haven't completed this challenge yet or it is not within the recent 20 submissions."));
        }

        if (!submissions.Any(s => acceptedLanguages.Contains(s.Lang)))
        {
            var expected = request.Category == ChallengeCategory.SQL ? "SQL" : "C#";
            return Result.Failure(new Error("LeetCode.WrongLanguage", $"This challenge was accepted in a different language. Solve it in {expected} to earn the XP."));
        }

        try
        {
            await MarkChallengeAsCompleted(new MarkChallengeCompletedRequest(request.ChallengeId, request.UserId));

            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("LeetCode.Unexpected", ex.Message));
        }
    }
}
