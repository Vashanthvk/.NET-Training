namespace EmployeeManagement.Api.Services;

public interface IApplicationInfo
{
    string Name { get; }

    string Environment { get; }
}