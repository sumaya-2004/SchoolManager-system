using Microsoft.AspNetCore.Mvc;
using SchoolManager.Models;

namespace SchoolManager.Controllers
{
    public class CoursesController : Controller
    {
        public static List<Course> courses = new List<Course>();

        public IActionResult Index(string searchString)
        {
            if (courses.Count == 0)
            {
                courses.Add(new Course
                {
                    Id = 1,
                    Name = "Programming",
                    Hours = 3
                });

                courses.Add(new Course
                {
                    Id = 2,
                    Name = "Database",
                    Hours = 4
                });
                courses.Add(new Course
                {
                    Id = 3,
                    Name = "Networks",
                    Hours = 2
                });

                courses.Add(new Course
                {
                    Id = 4,
                    Name = "AI",
                    Hours = 3
                });

                courses.Add(new Course
                {
                    Id = 5,
                    Name = "Web Development",
                    Hours = 4
                });

                courses.Add(new Course
                {
                    Id = 6,
                    Name = "Operating Systems",
                    Hours = 3
                });

                courses.Add(new Course
                {
                    Id = 7,
                    Name = "Software Engineering",
                    Hours = 2
                });

                courses.Add(new Course
                {
                    Id = 8,
                    Name = "Cyber Security",
                    Hours = 3
                });
            }

            var filteredCourses = courses;

            if (!string.IsNullOrEmpty(searchString))
            {
                filteredCourses = courses
                    .Where(c => c.Name.Contains(searchString))
                    .ToList();
            }

            return View(filteredCourses);
        }

        public IActionResult Create()   
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            course.Id = courses.Count + 1;

            courses.Add(course);

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            if (course != null)
            {
                courses.Remove(course);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            return View(course);
        }

        public IActionResult Edit(int id)
        {
            var course = courses.FirstOrDefault(c => c.Id == id);

            return View(course);
        }

        [HttpPost]
        public IActionResult Edit(Course course)
        {
            var existingCourse = courses.FirstOrDefault(c => c.Id == course.Id);

            if (existingCourse != null)
            {
                existingCourse.Name = course.Name;
                existingCourse.Hours = course.Hours;
            }

            return RedirectToAction("Index");
        }
    }
}