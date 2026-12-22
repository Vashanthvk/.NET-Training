namespace EmployeeManagement.Api.Services;

public class ApplicationInfo : IApplicationInfo
{
    public ApplicationInfo(string name, string environment)
    {
        Name = name;
        Environment = environment;
    }

    public string Name { get; }

    public string Environment { get; }
}