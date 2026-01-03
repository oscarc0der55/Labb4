using System;
using System.Collections.Generic;

namespace Labb4.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string EmpName { get; set; } = null!;

    public string EmpEmail { get; set; } = null!;

    public int DepartmentId { get; set; }

    public int EmpYears { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Salary> Salaries { get; set; } = new List<Salary>();
}
