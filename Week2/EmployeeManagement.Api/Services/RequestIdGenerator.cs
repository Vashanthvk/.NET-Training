namespace EmployeeManagement.Api.Services;

public class RequestIdGenerator : IRequestIdGenerator
{
    public string CreateRequestId()
    {
        return Guid.NewGuid().ToString();
    }
}