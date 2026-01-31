using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AspcoreMvc.Models.CompanyDB;

public partial class Employees
{
    [Key]
    public int EmployeeId { get; set; }
    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    public string FirstName { get; set; } = null!;
    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    public string LastName { get; set; } = null!;

    public int? DepartmentId { get; set; }

    public virtual Departments? Department { get; set; }
}
