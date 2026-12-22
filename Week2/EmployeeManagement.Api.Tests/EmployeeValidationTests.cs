using System.ComponentModel.DataAnnotations;
using EmployeeManagement.Application.DTOs;
using Xunit;

namespace EmployeeManagement.Api.Tests;

public class EmployeeValidationTests
{
    [Fact]
    public void CreateRequest_WithValidValues_PassesValidation()
    {
        CreateEmployeeRequest request = new CreateEmployeeRequest
        {
            Id = 101,
            Name = "Arun",
            DepartmentId = 1,
            Salary = 50000
        };

        Assert.True(IsValid(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateRequest_WithInvalidId_FailsValidation(int id)
    {
        CreateEmployeeRequest request = CreateRequest();
        request.Id = id;

        Assert.False(IsValid(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void CreateRequest_WithInvalidSalary_FailsValidation(decimal salary)
    {
        CreateEmployeeRequest request = CreateRequest();
        request.Salary = salary;

        Assert.False(IsValid(request));
    }

    [Fact]
    public void CreateRequest_WithoutName_FailsValidation()
    {
        CreateEmployeeRequest request = CreateRequest();
        request.Name = "";

        Assert.False(IsValid(request));
    }

    [Fact]
    public void CreateRequest_WithInvalidDepartmentId_FailsValidation()
    {
        CreateEmployeeRequest request = CreateRequest();
        request.DepartmentId = 0;

        Assert.False(IsValid(request));
    }

    [Fact]
    public void QueryParameters_WithInvalidPageSize_FailsValidation()
    {
        EmployeeQueryParameters parameters = new EmployeeQueryParameters
        {
            PageSize = 101
        };

        Assert.False(IsValid(parameters));
    }

    [Fact]
    public void QueryParameters_WithUnsupportedSortField_FailsValidation()
    {
        EmployeeQueryParameters parameters = new EmployeeQueryParameters
        {
            SortBy = "department.Name"
        };

        Assert.False(IsValid(parameters));
    }

    private static CreateEmployeeRequest CreateRequest()
    {
        return new CreateEmployeeRequest
        {
            Id = 101,
            Name = "Arun",
            DepartmentId = 1,
            Salary = 50000
        };
    }

    private static bool IsValid(object request)
    {
        List<ValidationResult> results = new List<ValidationResult>();
        ValidationContext context = new ValidationContext(request);

        return Validator.TryValidateObject(
            request,
            context,
            results,
            validateAllProperties: true);
    }
}
