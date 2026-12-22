using System.Security.Claims;
using EmployeeManagement.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EmployeeManagement.Api.Tests;

public class EmployeeAuthorizationTests
{
    [Fact]
    public async Task Reader_CanRead_ButCannotManageEmployees()
    {
        using ServiceProvider services = CreateServices();
        IAuthorizationService authorization = services.GetRequiredService<IAuthorizationService>();
        ClaimsPrincipal reader = CreateUser(EmployeeRoles.Reader);

        AuthorizationResult canRead = await authorization.AuthorizeAsync(
            reader, null, EmployeePolicies.ReadEmployees);
        AuthorizationResult canManage = await authorization.AuthorizeAsync(
            reader, null, EmployeePolicies.ManageEmployees);

        Assert.True(canRead.Succeeded);
        Assert.False(canManage.Succeeded);
    }

    [Fact]
    public async Task Manager_CanReadAndManageEmployees()
    {
        using ServiceProvider services = CreateServices();
        IAuthorizationService authorization = services.GetRequiredService<IAuthorizationService>();
        ClaimsPrincipal manager = CreateUser(EmployeeRoles.Manager);

        AuthorizationResult canRead = await authorization.AuthorizeAsync(
            manager, null, EmployeePolicies.ReadEmployees);
        AuthorizationResult canManage = await authorization.AuthorizeAsync(
            manager, null, EmployeePolicies.ManageEmployees);

        Assert.True(canRead.Succeeded);
        Assert.True(canManage.Succeeded);
    }

    private static ServiceProvider CreateServices()
    {
        ServiceCollection services = new ServiceCollection();
        services.AddLogging();
        services.AddEmployeeAuthorization();
        return services.BuildServiceProvider();
    }

    private static ClaimsPrincipal CreateUser(string role)
    {
        ClaimsIdentity identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Role, role) },
            authenticationType: "test");

        return new ClaimsPrincipal(identity);
    }
}