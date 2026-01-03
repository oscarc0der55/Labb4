using System;
using System.Collections.Generic;

namespace Labb4.Models;

public partial class Salary
{
    public int SalaryId { get; set; }

    public int SalaryAmount { get; set; }

    public int EmployeeId { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;
}
