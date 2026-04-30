using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.Models;
using Xunit;

namespace ServiceDesk.API.Tests;

public class TokenServiceTests
{
    [Fact]
    public void GenerateToken_IncludesUserIdEmailRoleIssuerAndAudience()
    {
        var service = new TokenService(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-secret-key-test-secret-key-123456",
                ["Jwt:Issuer"] = "ServiceDesk.Tests",
                ["Jwt:Audience"] = "ServiceDesk.Client",
                ["Jwt:ExpiresHours"] = "2",
            })
            .Build());
        var user = new ApplicationUser
        {
            Id = "user-1",
            Email = "user@test.ru",
            UserName = "user@test.ru",
            DisplayName = "Клиент",
        };

        var token = service.GenerateToken(user, "Manager");
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("ServiceDesk.Tests", jwt.Issuer);
        Assert.Contains("ServiceDesk.Client", jwt.Audiences);
        Assert.Equal("user-1", jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("user@test.ru", jwt.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("Manager", jwt.Claims.Single(claim => claim.Type == ClaimTypes.Role).Value);
        Assert.True(jwt.ValidTo > DateTime.UtcNow);
    }
}
