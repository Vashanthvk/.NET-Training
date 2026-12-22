using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Application.DTOs;

public class EmployeeQueryParameters
{
    [Range(1, int.MaxValue)]
    public int? DepartmentId { get; set; }

    [Range(typeof(decimal), "0", "999999999")]
    public decimal? MinimumSalary { get; set; }

    [RegularExpression("(?i)^(id|name|salary)$")]
    public string SortBy { get; set; } = "id";

    public bool Descending { get; set; }

    [Range(1, 1000000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}