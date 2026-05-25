using Microsoft.AspNetCore.Mvc;
using SchoolManager.Data;
using SchoolManager.Models;

namespace SchoolManager.Controllers
{
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }
        public static List<Student> students = new List<Student>();
        public IActionResult Index(string searchString)
        {
            if (students.Count == 0)
            {
                students.Add(new Student
                {
                    Id = 1,
                    Name = "Ali",
                    Gender = "Male",
                    Email = "ali@gmail.com",
                    PhoneNumber = "0911111111"
                });

                students.Add(new Student
                {
                    Id = 2,
                    Name = "Sara",
                    Gender = "Female",
                    Email = "sara@gmail.com",
                    PhoneNumber = "0922222222"
                });
                students.Add(new Student
                {
                    Id = 3,
                    Name = "Ahmed",
                    Gender = "Male",
                    Email = "ahmed@gmail.com",
                    PhoneNumber = "0933333333"
                });

                students.Add(new Student
                {
                    Id = 4,
                    Name = "Mona",
                    Gender = "Female",
                    Email = "mona@gmail.com",
                    PhoneNumber = "0944444444"
                });

                students.Add(new Student
                {
                    Id = 5,
                    Name = "Khaled",
                    Gender = "Male",
                    Email = "khaled@gmail.com",
                    PhoneNumber = "0955555555"
                });

                students.Add(new Student
                {
                    Id = 6,
                    Name = "Salma",
                    Gender = "Female",
                    Email = "salma@gmail.com",
                    PhoneNumber = "0966666666"
                });

                students.Add(new Student
                {
                    Id = 7,
                    Name = "Omar",
                    Gender = "Male",
                    Email = "omar@gmail.com",
                    PhoneNumber = "0977777777"
                });

                students.Add(new Student
                {
                    Id = 8,
                    Name = "Lina",
                    Gender = "Female",
                    Email = "lina@gmail.com",
                    PhoneNumber = "0988888888"
                });
            }

            var filteredStudents = students;

            if (!string.IsNullOrEmpty(searchString))
            {
                filteredStudents = students
                    .Where(s => s.Name.Contains(searchString))
                    .ToList();
            }

            return View(filteredStudents);
        }


        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            student.Id = students.Count + 1;

            students.Add(student);

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student != null)
            {
                students.Remove(student);
            }

            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            return View(student);
        }
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            return View(student);
        }

        [HttpPost]
        public IActionResult Edit(Student student)
        {
            var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);

            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Gender = student.Gender;
                existingStudent.Email = student.Email;
                existingStudent.PhoneNumber = student.PhoneNumber;
            }

            return RedirectToAction("Index");
        }



    }
}