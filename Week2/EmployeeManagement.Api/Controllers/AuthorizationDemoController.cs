using EmployeeManagement.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Api.Controllers;

[ApiController]
[Route("api/authorization-demo")]
public class AuthorizationDemoController : ControllerBase
{
    [HttpGet("read")]
    [Authorize(Policy = EmployeePolicies.ReadEmployees)]
    public IActionResult Read()
    {
        return Ok(new { message = "You are authorized to read employee data." });
    }

    [HttpGet("manage")]
    [Authorize(Policy = EmployeePolicies.ManageEmployees)]
    public IActionResult Manage()
    {
        return Ok(new { message = "You are authorized to manage employees." });
    }
}