CREATE DATABASE Labb4
GO 
USE Labb4
GO

CREATE TABLE Department(
DepartmentId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
DepartmentName NVARCHAR(50) NOT NULL,

);

CREATE TABLE Employee(
EmployeeId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
Emp_Name NVARCHAR(50) NOT NULL,
Emp_Email NVARCHAR(100) NOT NULL,
DepartmentId INT NOT NULL,
Emp_Years INT NOT NULL,

CONSTRAINT Department_DepartmentId FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId)
);

CREATE TABLE Class(
ClassId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
Class_Name NVARCHAR(50) NOT NULL,
EmployeeId INT NOT NULL,

CONSTRAINT Employee_EmployeeId FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);

CREATE TABLE Student(
StudentId INT PRIMARY KEY IDENTITY (100,1) NOT NULL,
Student_FirstName NVARCHAR(50) NOT NULL,
Student_LastName NVARCHAR(50) NOT NULL,
Socialsecnumber NVARCHAR(100) NOT NULL,
Student_Email NVARCHAR(100) NOT NULL,
ClassId INT NOT NULL,

CONSTRAINT Class_ClassId FOREIGN KEY (ClassId) REFERENCES Class(ClassId)
);

CREATE TABLE Course(
CourseId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
CourseName NVARCHAR(100) NOT NULL,
Course_StartDate DATE NOT NULL,
Course_EndDate Date NOT NULL,
ClassId INT NOT NULL,

FOREIGN KEY (ClassId) REFERENCES Class(ClassId)

);

CREATE TABLE Grade(
GradeId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
Grades INT NOT NULL,
Grade_Date DATE NOT NULL,
StudentId INT NOT NULL,
EmployeeId INT NOT NULL,
CourseId INT NOT NULL,

CONSTRAINT Student_StudentId FOREIGN KEY (StudentId) REFERENCES Student(StudentId),
CONSTRAINT Course_CourseId FOREIGN KEY (CourseId) REFERENCES Course(CourseId),
FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);

CREATE TABLE Salary(
SalaryId INT PRIMARY KEY IDENTITY (1,1) NOT NULL,
SalaryAmount INT NOT NULL,
EmployeeId INT NOT NULL,
DepartmentId INT NOT NULL,

FOREIGN KEY (DepartmentId) REFERENCES Department(DepartmentId),
FOREIGN KEY (EmployeeId) REFERENCES Employee(EmployeeId)
);

INSERT INTO Department(DepartmentName)
VALUES
('Lärare'),
('Rektor'),
('Administratör');

INSERT INTO Employee(Emp_Name, Emp_Email, DepartmentId, Emp_Years) 
VALUES
('OscarN', 'oscarn@mail.com', 1, 1),
('Flint', 'flint@mail.com', 1, 3),
('Räktor', 'räktor@mail.com', 2, 4),
('Admin', 'admin@mail.com', 3, 1),
('Larry', 'Larry@mail.com', 1, 2),
('Patrik', 'patrik@mail.com', 1, 6),
('Ella', 'ella@mail.com', 1, 2),
('Emmy', 'emmy@mail.com', 1, 4);

INSERT INTO Class(Class_Name, EmployeeId)
VALUES
('.NET25', 1),
('JS25', 1),
('DevOps25', 2),
('.NET25', 2);

INSERT INTO Student(Student_FirstName, Student_LastName , Socialsecnumber, Student_Email, ClassId)
VALUES
('Elev','Namn' ,'19990304-XXXX', 'elev@mail.com', 1),
('Oskar','Räka' , '19970904-XXXX', 'oskar@mail.com', 1),
('Amanda', 'Björn' ,'19990331-XXXX', 'amanda@mail.com', 1),
('Person', 'Människa' ,'19991111-XXXX', 'person@mail.com', 2),
('Kassandra', 'Fågelson' , '20010911-XXXX', 'kassandra@mail.com', 2),
('Linus','Magnusson' , '20020202-XXXX', 'linus@mail.com', 2),
('Karl', 'Kalle' ,'19980209-XXXX', 'karl@mail.com', 3),
('Emma', 'Råd' ,'20030101-XXXX', 'emma@mail.com', 3);

INSERT INTO Course(CourseName, Course_StartDate, Course_EndDate, ClassId)
VALUES
('Programmering med C#', '2025-09-01', '2025-11-16', 1),
('Programmering med Javascript', '2025-09-01', '2025-11-16', 2),
('Programmering med Python', '2025-09-01', '2025-09-22', 3),
('Databaser', '2025-11-17', '2026-01-11', 1),
('Backendutveckling med Javascript', '2025-11-17', '2026-01-11', 2);

INSERT INTO Grade(Grades, Grade_Date, StudentId, EmployeeId, CourseId)
VALUES
(3, '2025-11-16' , 100, 1, 1),
(3, '2025-11-16' , 101, 2, 1),
(5, '2025-11-16' , 102, 2, 1),
(1, '2025-11-09' , 103, 1, 2),
(3, '2025-11-09' , 104, 1, 2),
(3, '2025-11-09' , 105, 1, 2),
(4, '2025-11-06' , 106, 2, 3),
(3, '2025-11-06' , 107, 2, 3),
(3, '2026-01-05' , 100, 1, 4),
(2, '2026-01-05' , 101, 2, 4),
(4, '2026-01-05' , 102, 2, 4),
(1, '2026-01-05' , 103, 1, 5),
(3, '2026-01-05' , 104, 1, 5),
(2, '2026-01-05' , 105, 1, 5),
(2, '2026-01-05' , 106, 2, 5),
(1, '2026-01-05' , 107, 2, 5);

INSERT INTO Salary(SalaryAmount, EmployeeId, DepartmentId)
VALUES
(40000, 1, 1),
(41000, 2, 1),
(60000, 3, 2),
(45000, 4, 3),
(41000, 5, 1),
(44000, 6, 1),
(41000, 7, 1),
(43000, 8, 1);

---Query 1---
SELECT Department.DepartmentName, Employee.Emp_Name, Employee.Emp_Email, Employee.Emp_Years
FROM Employee
INNER JOIN Department
ON Employee.DepartmentId = Department.DepartmentId
ORDER BY DepartmentName DESC;


---Query 2---
SELECT Class.Class_Name, Student_FirstName, Student.Student_LastName, Course.CourseName, Employee.Emp_Name, Grade.Grades, Grade.Grade_Date
FROM Grade
LEFT JOIN Course
ON Grade.CourseId = Course.CourseId
LEFT JOIN Class
ON Course.ClassId = Class.ClassId
LEFT JOIN Student
ON Grade.StudentId = Student.StudentId
LEFT JOIN Employee
ON Grade.EmployeeId = Employee.EmployeeId
ORDER BY Grade_Date;

---Query 3---
SELECT Department.DepartmentName, SUM(Salary.SalaryAmount) as 'Total Salary'
FROM Salary
INNER JOIN Department
ON Salary.DepartmentId = Department.DepartmentId
GROUP BY DepartmentName

--Query 4---
SELECT Department.DepartmentName, AVG(Salary.SalaryAmount) as 'Average Salary'
FROM Salary
INNER JOIN Department
ON Salary.DepartmentId = Department.DepartmentId
Group by DepartmentName

---Query 5--- 
CREATE PROCEDURE selectStudentId 
	@StudentId INT
AS
SELECT * FROM Student
WHERE StudentId = @StudentId
GO

EXEC SelectStudentId @StudentId = 100;

