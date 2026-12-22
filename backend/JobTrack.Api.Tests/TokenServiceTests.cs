using System.Text;
using JobTrack.Api.Models;
using JobTrack.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JobTrack.Api.Tests;

public class TokenServiceTests
{
    private const string Key = "test-signing-key-that-is-long-enough-1234567890";

    private static IConfiguration CreateConfig() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Key,
                ["Jwt:Issuer"] = "JobTrack.Api",
                ["Jwt:Audience"] = "JobTrack.Web",
                ["Jwt:ExpiryMinutes"] = "60"
            })
            .Build();

    [Fact]
    public async Task Created_token_is_valid_and_contains_the_user_id()
    {
        var service = new TokenService(CreateConfig());
        var user = new User { Id = 42, Email = "test@test.com", FullName = "Test User" };

        var (token, expiresAt) = service.CreateToken(user);

        // Validate the token exactly like the API does
        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = "JobTrack.Api",
            ValidAudience = "JobTrack.Web",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key))
        });

        Assert.True(result.IsValid);
        Assert.Equal("42", result.ClaimsIdentity.FindFirst("sub")?.Value);
        Assert.Equal("test@test.com", result.ClaimsIdentity.FindFirst("email")?.Value);
        Assert.InRange(expiresAt, DateTime.UtcNow.AddMinutes(59), DateTime.UtcNow.AddMinutes(61));
    }

    [Fact]
    public async Task Token_signed_with_a_different_key_is_rejected()
    {
        var (token, _) = new TokenService(CreateConfig()).CreateToken(new User { Id = 1, Email = "a@a.com", FullName = "A" });

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = "JobTrack.Api",
            ValidAudience = "JobTrack.Web",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("a-completely-different-key-of-enough-length-000"))
        });

        Assert.False(result.IsValid);
    }
}
