using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Entities;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.Api.Tests;

public class EmployeeServiceTests
{
    [Fact]
    public async Task CreateAsync_AddsEmployee()
    {
        using EmployeeDbContext context = CreateContext();
        EmployeeService service = CreateService(context);

        EmployeeResponse? created = await service.CreateAsync(CreateEmployee(), CancellationToken.None);
        EmployeeResponse? savedEmployee = await service.GetByIdAsync(101, CancellationToken.None);

        Assert.NotNull(created);
        Assert.NotNull(savedEmployee);
        Assert.Equal("Arun", savedEmployee.Name);
        Assert.Equal(1, savedEmployee.DepartmentId);
        Assert.Equal("IT", savedEmployee.DepartmentName);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNullForDuplicateId()
    {
        using EmployeeDbContext context = CreateContext();
        EmployeeService service = CreateService(context);
        await service.CreateAsync(CreateEmployee(), CancellationToken.None);

        EmployeeResponse? created = await service.CreateAsync(CreateEmployee(), CancellationToken.None);

        Assert.Null(created);
        PagedResult<EmployeeResponse> page = await service.GetAllAsync(
            new EmployeeQueryParameters(), CancellationToken.None);
        Assert.Single(page.Items);
    }

    [Fact]
    public async Task UpdateAsync_ChangesSavedEmployee()
    {
        using EmployeeDbContext context = CreateContext();
        EmployeeService service = CreateService(context);
        await service.CreateAsync(CreateEmployee(), CancellationToken.None);
        UpdateEmployeeRequest updatedEmployee = new UpdateEmployeeRequest
        {
            Name = "Arun Kumar",
            DepartmentId = 2,
            Salary = 60000
        };

        bool updated = await service.UpdateAsync(
            101, updatedEmployee, CancellationToken.None);
        EmployeeResponse? savedEmployee = await service.GetByIdAsync(101, CancellationToken.None);

        Assert.True(updated);
        Assert.NotNull(savedEmployee);
        Assert.Equal("Arun Kumar", savedEmployee.Name);
        Assert.Equal("Finance", savedEmployee.DepartmentName);
        Assert.Equal(60000, savedEmployee.Salary);
    }

    [Fact]
    public async Task DeleteAsync_RemovesSavedEmployee()
    {
        using EmployeeDbContext context = CreateContext();
        EmployeeService service = CreateService(context);
        await service.CreateAsync(CreateEmployee(), CancellationToken.None);

        bool deleted = await service.DeleteAsync(101, CancellationToken.None);

        Assert.True(deleted);
        PagedResult<EmployeeResponse> page = await service.GetAllAsync(
            new EmployeeQueryParameters(), CancellationToken.None);
        Assert.Empty(page.Items);
    }

    [Fact]
    public async Task GetAllAsync_FiltersSortsAndPaginatesEmployees()
    {
        using EmployeeDbContext context = CreateContext();
        EmployeeService service = CreateService(context);
        await service.CreateAsync(CreateEmployee(101, "Arun", 1, 30000), CancellationToken.None);
        await service.CreateAsync(CreateEmployee(102, "Kamala", 1, 50000), CancellationToken.None);
        await service.CreateAsync(CreateEmployee(103, "Vimal", 2, 60000), CancellationToken.None);
        await service.CreateAsync(CreateEmployee(104, "Sri", 1, 70000), CancellationToken.None);
        EmployeeQueryParameters parameters = new EmployeeQueryParameters
        {
            DepartmentId = 1,
            MinimumSalary = 40000,
            SortBy = "salary",
            Descending = true,
            Page = 1,
            PageSize = 1
        };

        PagedResult<EmployeeResponse> firstPage = await service.GetAllAsync(
            parameters, CancellationToken.None);
        parameters.Page = 2;
        PagedResult<EmployeeResponse> secondPage = await service.GetAllAsync(
            parameters, CancellationToken.None);

        Assert.Equal(2, firstPage.TotalCount);
        Assert.Equal(2, firstPage.TotalPages);
        Assert.Equal(104, Assert.Single(firstPage.Items).Id);
        Assert.Equal(102, Assert.Single(secondPage.Items).Id);
    }

    private static EmployeeDbContext CreateContext()
    {
        DbContextOptions<EmployeeDbContext> options = new DbContextOptionsBuilder<EmployeeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        EmployeeDbContext context = new EmployeeDbContext(options);
        context.Departments.AddRange(
            new Department { Id = 1, Name = "IT" },
            new Department { Id = 2, Name = "Finance" });
        context.SaveChanges();
        return context;
    }

    private static EmployeeService CreateService(EmployeeDbContext context)
    {
        EmployeeRepository repository = new EmployeeRepository(context);
        return new EmployeeService(repository);
    }

    private static CreateEmployeeRequest CreateEmployee(
        int id = 101,
        string name = "Arun",
        int departmentId = 1,
        decimal salary = 50000)
    {
        return new CreateEmployeeRequest
        {
            Id = id,
            Name = name,
            DepartmentId = departmentId,
            Salary = salary
        };
    }
}