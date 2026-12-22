using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Entities;
using EmployeeManagement.Application.Repositories;

namespace EmployeeManagement.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<PagedResult<EmployeeResponse>> GetAllAsync(
        EmployeeQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        PagedResult<Employee> page = await _employeeRepository.GetPageAsync(
            parameters, cancellationToken);

        return new PagedResult<EmployeeResponse>(
            page.Items.Select(ToResponse).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount,
            page.TotalPages);
    }

    public async Task<EmployeeResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        return employee == null ? null : ToResponse(employee);
    }

    public async Task<bool> DepartmentExistsAsync(
        int departmentId,
        CancellationToken cancellationToken)
    {
        return await _employeeRepository.DepartmentExistsAsync(
            departmentId, cancellationToken);
    }

    public async Task<EmployeeResponse?> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        bool alreadyExists = await _employeeRepository.ExistsAsync(
            request.Id, cancellationToken);

        if (alreadyExists)
        {
            return null;
        }

        Employee employee = new Employee
        {
            Id = request.Id,
            Name = request.Name,
            DepartmentId = request.DepartmentId,
            Salary = request.Salary
        };

        _employeeRepository.Add(employee);
        await _employeeRepository.SaveChangesAsync(cancellationToken);

        Employee? savedEmployee = await _employeeRepository.GetByIdAsync(
            employee.Id, cancellationToken);
        return savedEmployee == null ? null : ToResponse(savedEmployee);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        Employee? employee = await _employeeRepository.GetTrackedByIdAsync(
            id, cancellationToken);

        if (employee == null)
        {
            return false;
        }

        employee.Name = request.Name;
        employee.DepartmentId = request.DepartmentId;
        employee.Salary = request.Salary;

        await _employeeRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        Employee? employee = await _employeeRepository.GetTrackedByIdAsync(
            id, cancellationToken);

        if (employee == null)
        {
            return false;
        }

        _employeeRepository.Remove(employee);
        await _employeeRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static EmployeeResponse ToResponse(Employee employee)
    {
        return new EmployeeResponse(
            employee.Id,
            employee.Name,
            employee.DepartmentId,
            employee.Department.Name,
            employee.Salary);
    }
}