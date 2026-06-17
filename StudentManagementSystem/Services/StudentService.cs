using StudentRecordManagementSystem.Models;
using StudentRecordManagementSystem.Repository;

namespace StudentRecordManagementSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public User? Login(string username, string password)
        {
            var user = _studentRepository.Login(username);

            if (user == null)
                return null;

            if (string.IsNullOrEmpty(user.PasswordHash))
                return null;

            if (user.PasswordHash != password)
                return null;

            return user;
        }

        
        public (int StudentId, string RollNumber) CreateStudent(
            Student student,
            string username,
            string password)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username and password are required.");

            return _studentRepository.CreateStudent(
                student,
                username,
                password
            );
        }

        
        public List<Student> GetAllStudents()
        {
            return _studentRepository.GetAllStudents();
        }

        public Student? GetStudentByRollNumber(string rollNumber)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
                return null;

            return _studentRepository.GetStudentByRollNumber(rollNumber);
        }

        
        public Student? GetStudentById(int studentId)
        {
            if (studentId <= 0)
                return null;

            return _studentRepository.GetStudentById(studentId);
        }

        
        public bool UpdateStudentMarks(StudentEditMarksViewModel model)
        {
            if (model == null)
                return false;

            return _studentRepository.UpdateStudentMarks(model);
        }

        public bool DisableStudent(int studentId)
        {
            if (studentId <= 0)
                return false;

            return _studentRepository.DisableStudent(studentId);
        }

        
        public Student? GetStudentOwnRecord(int studentId)
        {
            if (studentId <= 0)
                return null;

            return _studentRepository.GetStudentOwnRecord(studentId);
        }
    }
}