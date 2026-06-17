using StudentRecordManagementSystem.Models;

namespace StudentRecordManagementSystem.Services
{
    public interface IStudentService
    {
        User? Login(string username, string password);
        (int StudentId, string RollNumber) CreateStudent(Student student, string username, string password);
        List<Student> GetAllStudents();
        Student? GetStudentByRollNumber(string rollNumber);
        Student? GetStudentById(int studentId);
        bool UpdateStudentMarks(StudentEditMarksViewModel model);
        bool DisableStudent(int studentId);
        Student? GetStudentOwnRecord(int studentId);
    }
}

