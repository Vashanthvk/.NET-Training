using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Entities;

namespace EmployeeManagement.Application.Repositories;

public interface IEmployeeRepository
{
    Task<PagedResult<Employee>> GetPageAsync(
        EmployeeQueryParameters parameters,
        CancellationToken cancellationToken);

    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Employee?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

    Task<bool> DepartmentExistsAsync(int departmentId, CancellationToken cancellationToken);

    void Add(Employee employee);

    void Remove(Employee employee);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}