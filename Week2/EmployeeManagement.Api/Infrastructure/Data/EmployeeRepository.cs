using EmployeeManagement.Application.Entities;
using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Infrastructure.Data;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly EmployeeDbContext _context;

    public EmployeeRepository(EmployeeDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Employee>> GetPageAsync(
        EmployeeQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        IQueryable<Employee> employees = _context.Employees
            .Include(employee => employee.Department)
            .AsNoTracking();

        if (parameters.DepartmentId.HasValue)
        {
            employees = employees.Where(employee =>
                employee.DepartmentId == parameters.DepartmentId.Value);
        }

        if (parameters.MinimumSalary.HasValue)
        {
            employees = employees.Where(employee =>
                employee.Salary >= parameters.MinimumSalary.Value);
        }

        int totalCount = await employees.CountAsync(cancellationToken);
        IOrderedQueryable<Employee> orderedEmployees = GetSortedEmployees(
            employees, parameters.SortBy, parameters.Descending);

        List<Employee> items = await orderedEmployees
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync(cancellationToken);

        int totalPages = (int)Math.Ceiling(totalCount / (double)parameters.PageSize);

        return new PagedResult<Employee>(
            items,
            parameters.Page,
            parameters.PageSize,
            totalCount,
            totalPages);
    }

    public async Task<Employee?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Employees
            .Include(employee => employee.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(employee => employee.Id == id, cancellationToken);
    }

    public async Task<Employee?> GetTrackedByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Employees.FindAsync(
            new object[] { id }, cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return await _context.Employees.AnyAsync(
            employee => employee.Id == id, cancellationToken);
    }

    public async Task<bool> DepartmentExistsAsync(
        int departmentId,
        CancellationToken cancellationToken)
    {
        return await _context.Departments.AnyAsync(
            department => department.Id == departmentId, cancellationToken);
    }

    public void Add(Employee employee)
    {
        _context.Employees.Add(employee);
    }

    public void Remove(Employee employee)
    {
        _context.Employees.Remove(employee);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static IOrderedQueryable<Employee> GetSortedEmployees(
        IQueryable<Employee> employees,
        string sortBy,
        bool descending)
    {
        if (sortBy.Equals("name", StringComparison.OrdinalIgnoreCase))
        {
            return descending
                ? employees.OrderByDescending(employee => employee.Name)
                    .ThenByDescending(employee => employee.Id)
                : employees.OrderBy(employee => employee.Name)
                    .ThenBy(employee => employee.Id);
        }

        if (sortBy.Equals("salary", StringComparison.OrdinalIgnoreCase))
        {
            return descending
                ? employees.OrderByDescending(employee => employee.Salary)
                    .ThenByDescending(employee => employee.Id)
                : employees.OrderBy(employee => employee.Salary)
                    .ThenBy(employee => employee.Id);
        }

        return descending
            ? employees.OrderByDescending(employee => employee.Id)
            : employees.OrderBy(employee => employee.Id);
    }
}