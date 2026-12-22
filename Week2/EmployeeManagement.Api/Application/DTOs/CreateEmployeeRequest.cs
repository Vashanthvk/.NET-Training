using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Application.DTOs;

public sealed class CreateEmployeeRequest
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Salary { get; set; }
}