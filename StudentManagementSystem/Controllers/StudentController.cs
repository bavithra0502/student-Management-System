using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRecordManagementSystem.Services;
using System.Security.Claims;

namespace StudentRecordManagementSystem.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult MyRecord()
        {
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentIdClaim))
                return Unauthorized();

            int studentId = Convert.ToInt32(studentIdClaim);

            var student = _studentService.GetStudentOwnRecord(studentId);

            if (student == null)
                return NotFound();

            return View(student);
        }

        public IActionResult ViewRecordById(int id)
        {
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (string.IsNullOrEmpty(studentIdClaim))
                return Unauthorized();

            int loggedInStudentId = Convert.ToInt32(studentIdClaim);

            if (loggedInStudentId != id)
                return Unauthorized();

            var student = _studentService.GetStudentOwnRecord(id);

            if (student == null)
                return NotFound();

            return View("MyRecord", student);
        }
    }
}

