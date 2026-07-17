using HotChocolate.Authorization;
using MangaWorkflow.GraphQLAPIWebApp.HuyNQ.Commons;
using MangaWorkflow.Services.HuyNQ;
using MangaWorkflow.Services.HuyNQ.DTOs.Chapter;
using MangaWorkflow.Services.HuyNQ.DTOs.User;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MangaWorkflow.GraphQLAPIWebApp.HuyNQ.GraphQLs;

public class Mutations
{
    private readonly IChapterHuyNqService _chapterHuyNqService;

    public Mutations(IChapterHuyNqService chapterHuyNqService) => _chapterHuyNqService = chapterHuyNqService;

    /// <summary>Authenticates a user and returns a signed JWT (empty string for guests).</summary>
    public async Task<string> LoginAsync(
        GetUserAccountRequest request,
        [Service] ISystemUserAccountService userAccountService,
        [Service] IConfiguration config)
    {
        ValidationHelper.Validate(request);

        var user = await userAccountService.GetUserAccount(request)
            ?? throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("Invalid username or password.")
                    .SetCode("UNAUTHORIZED")
                    .Build());

        return JwtTokenGenerator.Generate(user, config);
    }

    /// <summary>Revokes the caller's token so it can no longer be used.</summary>
    [Authorize]
    public bool Logout(
        [Service] ITokenBlacklistService tokenBlacklist,
        [Service] IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        var jti = user?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

        if (string.IsNullOrEmpty(jti))
            throw new GraphQLException(
                ErrorBuilder.New()
                    .SetMessage("Token does not contain a valid identifier.")
                    .SetCode("BAD_REQUEST")
                    .Build());

        tokenBlacklist.Revoke(jti, GetTokenExpiryUtc(user!));
        return true;
    }

    [Authorize(Roles = new[] { "1" })]
    public async Task<int> CreateAsync(ChapterCreateRequest request)
    {
        ValidationHelper.Validate(request);
        return await _chapterHuyNqService.CreateAsync(request);
    }

    [Authorize(Roles = new[] { "1" })]
    public async Task<int> UpdateAsync(int id, ChapterUpdateRequest request)
    {
        ValidationHelper.Validate(request);
        return await _chapterHuyNqService.UpdateAsync(id, request);
    }

    [Authorize(Roles = new[] { "1" })]
    public async Task<bool> DeleteAsync(int id)
        => await _chapterHuyNqService.DeleteAsync(id);

    private static DateTime GetTokenExpiryUtc(ClaimsPrincipal user)
    {
        var expClaim = user.FindFirst(JwtRegisteredClaimNames.Exp)?.Value;

        if (long.TryParse(expClaim, out var expSeconds))
            return DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime;

        // Fallback: mirror the token lifetime used at login.
        return DateTime.UtcNow.AddMinutes(120);
    }
}
