using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRecordManagementSystem.Models;
using StudentRecordManagementSystem.Services;

namespace StudentRecordManagementSystem.Controllers
{
    [Authorize(Roles = "Invigilator")]
    public class InvigilatorController : Controller
    {
        private readonly IStudentService _studentService;

        public InvigilatorController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Dashboard()
        {
            var students = _studentService.GetAllStudents();

            var model = new DashboardViewModel
            {
                TotalStudents = students.Count,
                ActiveStudents = students.Count(x => x.IsActive),
                RecentStudents = students.Take(5).ToList()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(Student model, string username, string password)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Student username and password are required.";
                return View(model);
            }

            var result = _studentService.CreateStudent(model, username, password);

            TempData["Success"] = $"Student created successfully. Roll Number: {result.RollNumber}";
            return RedirectToAction("ViewStudents");
        }

        public IActionResult ViewStudents()
        {
            var students = _studentService.GetAllStudents();
            return View(students);
        }

        [HttpGet]
        public IActionResult SearchStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SearchStudent(string rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);
            return View(student);
        }

        [HttpGet]
        public IActionResult EditMarks(string rollNumber)
        {
            var student = _studentService.GetStudentByRollNumber(rollNumber);
            if (student == null)
                return NotFound();

            var model = new StudentEditMarksViewModel
            {
                StudentId = student.StudentId,
                RollNumber = student.RollNumber!,
                StudentName = student.StudentName,
                Maths = student.Maths,
                Physics = student.Physics,
                Chemistry = student.Chemistry,
                English = student.English,
                Programming = student.Programming
            };

            return View(model);
        }

        [HttpPost]
        public JsonResult UpdateMarksAjax([FromBody] StudentEditMarksViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid data." });
            }

            bool updated = _studentService.UpdateStudentMarks(model);

            return Json(new
            {
                success = updated,
                message = updated ? "Marks updated successfully." : "Update failed."
            });
        }

        [HttpPost]
        public IActionResult DisableStudent(int studentId)
        {
            bool result = _studentService.DisableStudent(studentId);

            TempData["Success"] = result ? "Student disabled successfully." : "Failed to disable student.";
            return RedirectToAction("ViewStudents");
        }
    }
}

