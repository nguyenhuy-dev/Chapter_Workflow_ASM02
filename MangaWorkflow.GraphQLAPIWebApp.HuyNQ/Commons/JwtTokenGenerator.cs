using MangaWorkflow.Services.HuyNQ.DTOs.User;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MangaWorkflow.GraphQLAPIWebApp.HuyNQ.Commons;

/// <summary>
/// Builds signed JWTs for authenticated users, mirroring the token shape used
/// by the ASM01 REST API (jti, name and role claims, 120-minute lifetime).
/// </summary>
public static class JwtTokenGenerator
{
    public static string Generate(GetUserAccountResponse user, IConfiguration config)
    {
        // Role 3 (guest) is not issued a token, matching the ASM01 behaviour.
        if (user.RoleId == 3)
            return string.Empty;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            config["Jwt:Issuer"],
            config["Jwt:Audience"],
            new Claim[]
            {
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new(ClaimTypes.Role, user.RoleId.ToString()),
            },
            expires: DateTime.Now.AddMinutes(120),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
