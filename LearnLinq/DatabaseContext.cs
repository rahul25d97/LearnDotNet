using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnLinq
{
    internal class DatabaseContext
    {
        public static List<Student> Students = new List<Student>()
        {
            new Student(){Id=1,StudentName="Rahul",DepartmentId=2}
            , new Student(){Id=2,StudentName="Pooja"}
            , new Student(){Id=3,StudentName="Rakesh",DepartmentId=3}
            , new Student(){Id=4,StudentName="Radhika",DepartmentId=2}
            , new Student(){Id=5,StudentName="Anuja"}
            , new Student(){Id=6,StudentName="Akanksha",DepartmentId=1}
            , new Student(){Id=7,StudentName="Adarsh",DepartmentId=3}
            , new Student(){Id=8,StudentName="Asmita",DepartmentId=3}
            , new Student(){Id=9,StudentName="Aakash",DepartmentId=1}

        };

        public static List<Department> Departments = new List<Department>()
        {
            new Department() {Id=1, DepartmentName = "IT"},
            new Department() {Id=2, DepartmentName = "Mechanical"},
            new Department() {Id=3, DepartmentName = "Civil"},
        };

        public static List<Course> Courses = new List<Course>()
        {
            new Course() {Id=1, CourseName = "C++"},
            new Course() {Id=2, CourseName = "C#"},
            new Course() {Id=3, CourseName = "Java"},
            new Course() {Id=5, CourseName = "CAD"},
        };

        public static List<StudentCourseMapping> SCMapping = new List<StudentCourseMapping>()
        {
            new StudentCourseMapping() { Id=1 , StudentId = 1, CourseId = 1 },
            new StudentCourseMapping() { Id=2 , StudentId = 3, CourseId = 4 },
            new StudentCourseMapping() { Id=3 , StudentId = 6, CourseId = 2 },
            new StudentCourseMapping() { Id=4 , StudentId = 7, CourseId = 1 }
        };


    }

    internal class Student
    {
        public int Id { get; set; }
        public string? StudentName { get; set; }
        public int DepartmentId { get; set; }
    }

    internal class Department
    {
        public int Id { get; set; }
        public string? DepartmentName { get; set; }

    }

    internal class Course
    {
        public int Id { get; set; }
        public string? CourseName { get;set; }
    }

    internal class StudentCourseMapping
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
    }
     
}
