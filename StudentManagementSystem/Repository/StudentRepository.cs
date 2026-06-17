using Microsoft.Data.SqlClient;
using StudentRecordManagementSystem.Models;
using System.Data;

namespace StudentRecordManagementSystem.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStrMVC")!;
        }

        public User? Login(string username)
        {
            User? user = null;

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_Login", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Username", username);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = new User
                {
                    UserId = Convert.ToInt32(reader["UserId"]),
                    Username = reader["Username"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    RoleId = Convert.ToInt32(reader["RoleId"]),
                    RoleName = reader["RoleName"].ToString()!,
                    StudentId = reader["StudentId"] == DBNull.Value ? null : Convert.ToInt32(reader["StudentId"]),
                    IsActive = Convert.ToBoolean(reader["IsActive"])
                };
            }

            return user;
        }

        public (int StudentId, string RollNumber) CreateStudent(Student student, string username, string passwordHash)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_CreateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StudentName", student.StudentName);
            cmd.Parameters.AddWithValue("@Maths", student.Maths);
            cmd.Parameters.AddWithValue("@Physics", student.Physics);
            cmd.Parameters.AddWithValue("@Chemistry", student.Chemistry);
            cmd.Parameters.AddWithValue("@English", student.English);
            cmd.Parameters.AddWithValue("@Programming", student.Programming);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return (
                    Convert.ToInt32(reader["StudentId"]),
                    reader["RollNumber"].ToString()!
                );
            }

            return (0, string.Empty);
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new();

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                students.Add(MapStudent(reader));
            }

            return students;
        }

        public Student? GetStudentByRollNumber(string rollNumber)
        {
            Student? student = null;

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetStudentByRollNumber", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RollNumber", rollNumber);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                student = MapStudent(reader);
            }

            return student;
        }

        public Student? GetStudentById(int studentId)
        {
            return GetAllStudents().FirstOrDefault(x => x.StudentId == studentId);
        }

        public bool UpdateStudentMarks(StudentEditMarksViewModel model)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_UpdateStudentMarks", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StudentId", model.StudentId);
            cmd.Parameters.AddWithValue("@Maths", model.Maths);
            cmd.Parameters.AddWithValue("@Physics", model.Physics);
            cmd.Parameters.AddWithValue("@Chemistry", model.Chemistry);
            cmd.Parameters.AddWithValue("@English", model.English);
            cmd.Parameters.AddWithValue("@Programming", model.Programming);

            con.Open();
            object? result = cmd.ExecuteScalar();

            return result != null && Convert.ToInt32(result) > 0;
        }

        public bool DisableStudent(int studentId)
        {
            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_DisableStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StudentId", studentId);

            con.Open();
            object? result = cmd.ExecuteScalar();

            return result != null && Convert.ToInt32(result) > 0;
        }

        public Student? GetStudentOwnRecord(int studentId)
        {
            Student? student = null;

            using SqlConnection con = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetStudentOwnRecord", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StudentId", studentId);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                student = MapStudent(reader);
            }

            return student;
        }

        private Student MapStudent(SqlDataReader reader)
        {
            return new Student
            {
                StudentId = Convert.ToInt32(reader["StudentId"]),
                RollNumber = reader["RollNumber"].ToString(),
                StudentName = reader["StudentName"].ToString()!,
                Maths = Convert.ToInt32(reader["Maths"]),
                Physics = Convert.ToInt32(reader["Physics"]),
                Chemistry = Convert.ToInt32(reader["Chemistry"]),
                English = Convert.ToInt32(reader["English"]),
                Programming = Convert.ToInt32(reader["Programming"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }
    }
}
