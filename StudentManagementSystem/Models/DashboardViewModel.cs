namespace StudentRecordManagementSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public List<Student> RecentStudents { get; set; } = new();
    }
}
