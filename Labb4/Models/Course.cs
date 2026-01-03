using System;
using System.Collections.Generic;

namespace Labb4.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public DateOnly CourseStartDate { get; set; }

    public DateOnly CourseEndDate { get; set; }

    public int ClassId { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
