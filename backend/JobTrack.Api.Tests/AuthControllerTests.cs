using JobTrack.Api.Controllers;
using JobTrack.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JobTrack.Api.Tests;

public class AuthControllerTests
{
    private static RegisterRequest NewUser(string email = "shivangi@test.com") =>
        new() { FullName = "Shivangi Sinha", Email = email, Password = "Test@1234" };

    [Fact]
    public async Task Register_returns_token_and_never_stores_the_plain_password()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new AuthController(db, new FakeTokenService());

        var result = await controller.Register(NewUser());

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<AuthResponse>(ok.Value);
        Assert.StartsWith("token-for-", response.Token);

        var saved = await db.Users.SingleAsync();
        Assert.NotEqual("Test@1234", saved.PasswordHash);
        Assert.False(string.IsNullOrEmpty(saved.PasswordHash));
    }

    [Fact]
    public async Task Register_with_existing_email_returns_409_even_with_different_case()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new AuthController(db, new FakeTokenService());
        await controller.Register(NewUser("shivangi@test.com"));

        var result = await controller.Register(NewUser("SHIVANGI@test.com"));

        Assert.IsType<ConflictObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_with_correct_password_returns_ok()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new AuthController(db, new FakeTokenService());
        await controller.Register(NewUser());

        var result = await controller.Login(new LoginRequest { Email = "shivangi@test.com", Password = "Test@1234" });

        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new AuthController(db, new FakeTokenService());
        await controller.Register(NewUser());

        var result = await controller.Login(new LoginRequest { Email = "shivangi@test.com", Password = "wrong-password" });

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_with_unknown_email_returns_401()
    {
        using var db = TestHelpers.CreateDb();
        var controller = new AuthController(db, new FakeTokenService());

        var result = await controller.Login(new LoginRequest { Email = "nobody@test.com", Password = "Test@1234" });

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
    }
}
