using System;
using System.Collections.Generic;
using Labb4.Models;
using Microsoft.EntityFrameworkCore;

namespace Labb4.Data;

public partial class Labb4DbContext : DbContext
{
    public Labb4DbContext()
    {
    }

    public Labb4DbContext(DbContextOptions<Labb4DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Salary> Salaries { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=OSCARS_LAPTOP;Database=Labb4;Integrated Security = True;  Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Class__CB1927C0C26C0C60");

            entity.ToTable("Class");

            entity.Property(e => e.ClassName)
                .HasMaxLength(50)
                .HasColumnName("Class_Name");

            entity.HasOne(d => d.Employee).WithMany(p => p.Classes)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Employee_EmployeeId");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__C92D71A7AB3DEA15");

            entity.ToTable("Course");

            entity.Property(e => e.CourseEndDate).HasColumnName("Course_EndDate");
            entity.Property(e => e.CourseName).HasMaxLength(100);
            entity.Property(e => e.CourseStartDate).HasColumnName("Course_StartDate");

            entity.HasOne(d => d.Class).WithMany(p => p.Courses)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Course__ClassId__0697FACD");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepartmentId).HasName("PK__Departme__B2079BEDDD2A9B1F");

            entity.ToTable("Department");

            entity.Property(e => e.DepartmentName).HasMaxLength(50);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F114EFEC04D");

            entity.ToTable("Employee");

            entity.Property(e => e.EmpEmail)
                .HasMaxLength(100)
                .HasColumnName("Emp_Email");
            entity.Property(e => e.EmpName)
                .HasMaxLength(50)
                .HasColumnName("Emp_Name");
            entity.Property(e => e.EmpYears).HasColumnName("Emp_Years");

            entity.HasOne(d => d.Department).WithMany(p => p.Employees)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Department_DepartmentId");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeId).HasName("PK__Grade__54F87A57C0837692");

            entity.ToTable("Grade");

            entity.Property(e => e.GradeDate).HasColumnName("Grade_Date");

            entity.HasOne(d => d.Course).WithMany(p => p.Grades)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Course_CourseId");

            entity.HasOne(d => d.Employee).WithMany(p => p.Grades)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Grade__EmployeeI__0B5CAFEA");

            entity.HasOne(d => d.Student).WithMany(p => p.Grades)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Student_StudentId");
        });

        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(e => e.SalaryId).HasName("PK__Salary__4BE2045747EFC8D8");

            entity.ToTable("Salary");

            entity.HasOne(d => d.Department).WithMany(p => p.Salaries)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Salary__Departme__0E391C95");

            entity.HasOne(d => d.Employee).WithMany(p => p.Salaries)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Salary__Employee__0F2D40CE");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__Student__32C52B995B50B3AA");

            entity.ToTable("Student");

            entity.Property(e => e.Socialsecnumber).HasMaxLength(100);
            entity.Property(e => e.StudentEmail)
                .HasMaxLength(100)
                .HasColumnName("Student_Email");
            entity.Property(e => e.StudentFirstName)
                .HasMaxLength(50)
                .HasColumnName("Student_FirstName");
            entity.Property(e => e.StudentLastName)
                .HasMaxLength(50)
                .HasColumnName("Student_LastName");

            entity.HasOne(d => d.Class).WithMany(p => p.Students)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Class_ClassId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
