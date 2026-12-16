using System.Security.Claims;
using FrituurApp.Accounts.Application.Accounts;
using FrituurApp.Accounts.Application.Contracts.Data;
using FrituurApp.Accounts.Infrastructure.Security;
using FrituurApp.Accounts.Infrastructure.WebApi.Controllers.Accounts;
using FrituurApp.Shared.Application.Contracts.Ports;
using Microsoft.AspNetCore.Http.HttpResults;

namespace FrituurApp.Accounts.Api.Tests;

public sealed class AccountsEndpointTests
{
    private sealed class FakeUseCase<TInput, TOutput>(TOutput result)
        : IUseCase<TInput, TOutput>
    {
        public TInput? LastInput { get; private set; }

        public Task<TOutput> Execute(TInput input)
        {
            LastInput = input;
            return Task.FromResult(result);
        }
    }

    [Fact]
    public async Task Register_ValidRequest_ReturnsCreatedAndMapsInput()
    {
        var expected = new AuthenticationData(
            "jwt-token",
            DateTime.UtcNow.AddMinutes(30),
            new AccountData(Guid.NewGuid(), "new@example.com", "New Customer", "Customer"));

        var useCase = new FakeUseCase<RegisterCustomerInput, AuthenticationData>(expected);

        var result = await RegisterController.Invoke(
            new RegisterRequest(
                new RegisterBody("new@example.com", "New Customer", "password123"),
                useCase));

        Assert.IsType<Created<AuthenticationData>>(result);
        Assert.Equal("/api/accounts/me", result.Location);
        Assert.Same(expected, result.Value);

        Assert.Equal(
            new RegisterCustomerInput("new@example.com", "New Customer", "password123"),
            useCase.LastInput);
    }

    [Fact]
    public async Task Login_ValidRequest_ReturnsOkAndMapsInput()
    {
        var expected = new AuthenticationData(
            "jwt-token",
            DateTime.UtcNow.AddMinutes(30),
            new AccountData(Guid.NewGuid(), "user@example.com", "User", "Customer"));

        var useCase = new FakeUseCase<LoginInput, AuthenticationData>(expected);

        var result = await LoginController.Invoke(
            new LoginRequest(
                new LoginBody("user@example.com", "password123"),
                useCase));

        Assert.IsType<Ok<AuthenticationData>>(result);
        Assert.Same(expected, result.Value);

        Assert.Equal(
            new LoginInput("user@example.com", "password123"),
            useCase.LastInput);
    }

    [Fact]
    public async Task GetMe_ValidSubjectClaim_ReturnsAccount()
    {
        var id = Guid.NewGuid();

        var expected = new AccountData(
            id,
            "user@example.com",
            "User",
            "Customer");

        var useCase = new FakeUseCase<GetAccountByIdInput, AccountData>(expected);

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                [new Claim(AccountClaimTypes.Subject, id.ToString())],
                "Test"));

        var result = await GetMeController.Invoke(
            new GetMeRequest(principal, useCase));

        var ok = Assert.IsType<Ok<AccountData>>(result.Result);

        Assert.Same(expected, ok.Value);
        Assert.Equal(new GetAccountByIdInput(id), useCase.LastInput);
    }

    [Fact]
    public async Task GetMe_MissingSubjectClaim_ReturnsUnauthorizedWithoutCallingUseCase()
    {
        var useCase = new FakeUseCase<GetAccountByIdInput, AccountData>(
            new AccountData(Guid.NewGuid(), "user@example.com", "User", "Customer"));

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "User")],
                "Test"));

        var result = await GetMeController.Invoke(
            new GetMeRequest(principal, useCase));

        Assert.IsType<UnauthorizedHttpResult>(result.Result);
        Assert.Null(useCase.LastInput);
    }

    [Fact]
    public async Task GetMe_InvalidSubjectClaim_ReturnsUnauthorizedWithoutCallingUseCase()
    {
        var useCase = new FakeUseCase<GetAccountByIdInput, AccountData>(
            new AccountData(Guid.NewGuid(), "user@example.com", "User", "Customer"));

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                [new Claim(AccountClaimTypes.Subject, "not-a-guid")],
                "Test"));

        var result = await GetMeController.Invoke(
            new GetMeRequest(principal, useCase));

        Assert.IsType<UnauthorizedHttpResult>(result.Result);
        Assert.Null(useCase.LastInput);
    }
}