namespace EmployeeManagement.Application.DTOs;

public sealed record EmployeeResponse(
    int Id,
    string Name,
    int DepartmentId,
    string DepartmentName,
    decimal Salary);