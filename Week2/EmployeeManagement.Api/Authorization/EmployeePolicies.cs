using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Api.Authorization;

public static class EmployeePolicies
{
    public const string ReadEmployees = "ReadEmployees";
    public const string ManageEmployees = "ManageEmployees";

    public static IServiceCollection AddEmployeeAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(ReadEmployees, policy =>
                policy.RequireRole(EmployeeRoles.Reader, EmployeeRoles.Manager));

            options.AddPolicy(ManageEmployees, policy =>
                policy.RequireRole(EmployeeRoles.Manager));
        });

        return services;
    }
}

public static class EmployeeRoles
{
    public const string Reader = "EmployeeReader";
    public const string Manager = "EmployeeManager";
}