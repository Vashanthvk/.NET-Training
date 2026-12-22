using EmployeeManagement.Application.DTOs;

namespace EmployeeManagement.Application.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeResponse>> GetAllAsync(
        EmployeeQueryParameters parameters,
        CancellationToken cancellationToken);

    Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken cancellationToken);

    Task<EmployeeResponse?> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken);

    Task<bool> UpdateAsync(
        int id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}