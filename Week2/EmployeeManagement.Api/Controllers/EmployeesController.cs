using EmployeeManagement.Application.DTOs;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Authorize(Policy = EmployeePolicies.ReadEmployees)]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<EmployeeResponse>>> GetAll(
        [FromQuery] EmployeeQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        return Ok(await _employeeService.GetAllAsync(parameters, cancellationToken));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        EmployeeResponse? employee = await _employeeService.GetByIdAsync(id, cancellationToken);

        if (employee == null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Employee not found",
                detail: $"No employee exists with ID {id}.");
        }

        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Policy = EmployeePolicies.ManageEmployees)]
    public async Task<ActionResult<EmployeeResponse>> Create(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        if (!await _employeeService.DepartmentExistsAsync(
                request.DepartmentId, cancellationToken))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Department not found",
                detail: $"No department exists with ID {request.DepartmentId}.");
        }

        EmployeeResponse? employee = await _employeeService.CreateAsync(
            request, cancellationToken);

        if (employee == null)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Employee ID already exists",
                detail: $"An employee with ID {request.Id} already exists.");
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = employee.Id },
            employee);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = EmployeePolicies.ManageEmployees)]
    public async Task<IActionResult> Update(
        int id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        if (!await _employeeService.DepartmentExistsAsync(
                request.DepartmentId, cancellationToken))
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Department not found",
                detail: $"No department exists with ID {request.DepartmentId}.");
        }

        bool updated = await _employeeService.UpdateAsync(id, request, cancellationToken);
        if (!updated)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Employee not found",
                detail: $"No employee exists with ID {id}.");
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = EmployeePolicies.ManageEmployees)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        bool deleted = await _employeeService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Employee not found",
                detail: $"No employee exists with ID {id}.");
        }

        return NoContent();
    }
}
