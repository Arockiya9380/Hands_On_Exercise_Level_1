using Microsoft.AspNetCore.Mvc;
using Level_1___Foundation_Building.Models;
using System.Collections.Generic;
using System.Linq;

namespace Level_1___Foundation_Building.Controllers
{
    public class StudentController : Controller
    {
        // GET: /Student/List
        public IActionResult List()
        {
            ViewData["Title"] = "Student List";
            ViewBag.Footer = "Student Management System";

            var students = new List<Student>
            {
                new Student { StudentId = 1, FullName = "Arun Kumar", Email = "arun@mail.com", Age = 21 },
                new Student { StudentId = 2, FullName = "Meena Devi", Email = "meena@mail.com", Age = 22 }
            };

            return View(students);
        }

        // GET: /Student/Details/1
        public IActionResult Details(int id)
        {
            var student = new Student
            {
                StudentId = id,
                FullName = "Arun Kumar",
                Email = "arun@mail.com",
                Age = 21
            };

            ViewBag.PageTitle = "Student Details";

            return View(student);
        }
    }
}
