using StudentRecordManagementSystem.Models;

namespace StudentRecordManagementSystem.Repository
{
    public interface IStudentRepository
    {
        User? Login(string username);
        (int StudentId, string RollNumber) CreateStudent(Student student, string username, string passwordHash);
        List<Student> GetAllStudents();
        Student? GetStudentByRollNumber(string rollNumber);
        Student? GetStudentById(int studentId);
        bool UpdateStudentMarks(StudentEditMarksViewModel model);
        bool DisableStudent(int studentId);
        Student? GetStudentOwnRecord(int studentId);
    }
}
