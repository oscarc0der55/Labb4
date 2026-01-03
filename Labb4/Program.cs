using Labb4.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Labb4.Data;
using System.Threading.Tasks;

namespace Labb4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            bool isRunning = true;
            //Var context for the daatabase and transaction to add grades
            using var context = new Labb4DbContext();
            await using var transaction = await context.Database.BeginTransactionAsync();

            while (isRunning)
            {
                Console.WriteLine("Välkommen till Labb4, välj vad du vill göra!");
                Console.WriteLine("1. Hur många lärare jobbar på de olika avdelningarna\n\r2. Visa alla studenter\n\r3. Visa alla aktiva kurser\n\r4. Sätt ett betyg på en elev\n\r5. Avsluta programmet");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        Console.WriteLine("1. Hur många lärare jobbar på de olika avdelningarna\n\r");
                        List<Employee> employees = context.Employees.ToList();
                        var query = employees
                            .GroupBy(e => e.DepartmentId)
                            .Select(g => new
                            {
                                DepartmentId = g.Key,
                                EmployeeCount = g.Count()
                            });
                        foreach (var result in query)
                        {
                            Console.WriteLine($"Avdelning {result.DepartmentId} har {result.EmployeeCount} anställda.");
                        }
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine("2. Visa alla studenter\n\r");
                        //Goes through all the lists to get all the necessary information but it's missing classes
                        List<Student> students = context.Students.ToList();
                        List<Grade> grades = context.Grades.ToList();
                        List<Course> courses = context.Courses.ToList();
                        List<Employee> teachers = context.Employees.ToList();
                        var studentGrades = (from g in grades
                                            join s in students on g.StudentId equals s.StudentId into sg
                                            join c in courses on g.CourseId equals c.CourseId into sc
                                            join t in teachers on g.EmployeeId equals t.EmployeeId into st
                                           
                                            select new
                                            {
                                                g, sg, sc, st
                                            });
                        foreach (var sg in studentGrades)
                            {
                            foreach (var student in sg.sg)
                            {
                                Console.WriteLine($"Student: {student.StudentFirstName} {student.StudentLastName}");
                            }
                            foreach (var course in sg.sc)
                            {
                                Console.WriteLine($" Kurs: {course.CourseName}");
                            }
                            foreach (var teacher in sg.st)
                            {
                                Console.WriteLine($" Betyg sattes av läraren: {teacher.EmpName}");
                            }
                            Console.WriteLine($" Betyg: {sg.g.Grades} Sattes: {sg.g.GradeDate}\n");
                        }
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("3. Visa alla aktiva kurser\n\r");
                        //Shows all active courses by comparing the end date with the current date
                        List<Course> acourse = context.Courses.ToList();
                        var activeCourses = acourse
                            .Where(c => c.CourseEndDate >= DateOnly.FromDateTime(DateTime.Now))
                            .ToList();
                        foreach (var course in activeCourses)
                        {
                            Console.WriteLine($"Kurs: {course.CourseName} Slutar: {course.CourseEndDate}");
                        }
                        Console.ReadKey();
                        break;


                    case "4":
                        Console.Clear();
                        Console.WriteLine("4. Sätt ett betyg på en elev\n\r");
                        //Checks if the database is connected
                        try
                        {
                            //Asks for input about students, courses, employees and grade value
                            Console.Write("Ange Student ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int studentId))
                            {
                                Console.WriteLine("Ogiltigt Student ID.");
                                Console.ReadKey();
                                break;
                            }

                            Console.Write("Ange Kurs ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int courseId))
                            {
                                Console.WriteLine("Ogiltigt Kurs ID.");
                                Console.ReadKey();
                                break;
                            }

                            Console.Write("Ange Lärare ID: ");
                            if (!int.TryParse(Console.ReadLine(), out int employeeId))
                            {
                                Console.WriteLine("Ogiltigt Lärare ID.");
                                Console.ReadKey();
                                break;
                            }
                            Console.Write("Ange Betyg (1-5): ");
                            if (!int.TryParse(Console.ReadLine(), out int gradeValue) || gradeValue < 1 || gradeValue > 5)
                            {
                                Console.WriteLine("Betyget måste vara ett tal mellan 1 och 5.");
                                Console.ReadKey();
                                break;
                            }
                            //Student will probably give you an error message because it starts on 100 not 1
                            var student = await context.Students.FindAsync(studentId);
                            if (student == null)
                            {
                                Console.WriteLine($"Ingen student hittades med ID {studentId}.");
                                Console.ReadKey();
                                break;
                            }

                            var course = await context.Courses.FindAsync(courseId);
                            if (course == null)
                            {
                                Console.WriteLine($"Ingen kurs hittades med ID {courseId}.");
                                Console.ReadKey();
                                break;
                            }

                            var employee = await context.Employees.FindAsync(employeeId);
                            if (employee == null)
                            {
                                Console.WriteLine($"Ingen lärare hittades med ID {employeeId}.");
                                Console.ReadKey();
                                break;
                            }

                            Grade newGrade = new Grade
                            {
                                StudentId = studentId,
                                CourseId = courseId,
                                EmployeeId = employeeId,
                                Grades = gradeValue,
                                GradeDate = DateOnly.FromDateTime(DateTime.Now)
                            };

                            context.Grades.Add(newGrade);
                            //If everything works out then try will save the changes and then send it to the database
                            try
                            {
                                await context.SaveChangesAsync();
                                // Commitar om du vill persist till DB inom din öppnade transaction
                                await transaction.CommitAsync();
                                Console.WriteLine("Betyget har lagts till!");
                            }
                            catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
                            {
                                // Skriv ut inner exception / bas-exception för att se SQL-felet
                                Console.WriteLine("Ett fel uppstod när databasen skulle uppdateras:");
                                Console.WriteLine(dbEx.GetBaseException().Message);
                                if (dbEx.InnerException != null)
                                    Console.WriteLine("Inner exception: " + dbEx.InnerException.Message);
                            }

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ett fel uppstod: {ex.Message}");
                        }
                        Console.ReadKey();
                        break;

                    case "5":
                        Console.Clear();
                        Console.WriteLine("Avslutar programmet...");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Välj mellan 1-5");

                        break;

                }

            }

        }
    }
}

