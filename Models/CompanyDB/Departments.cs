using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AspcoreMvc.Models.CompanyDB;

public partial class Departments
{
    [Key]
    public int DepartmentId { get; set; }
    [Required]
    [MaxLength(20)]
    [MinLength(2)]
    public string DepartmentName { get; set; } = null!;

    public virtual ICollection<Employees> Employees { get; set; } = new List<Employees>();
}
