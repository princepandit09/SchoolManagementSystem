using SchoolAttendanceManagement.Model;

namespace SchoolAttendanceManagement.Services
{
    public interface IAttendanceService
    {
        public List<StudentAttendanceDetails> GetStudentAttendanceDetails();
        public StudentAttendanceDetails? GetAttendanceDetailsByStudentId(int StudentId);
        public bool SaveAttendanceDetails(StudentAttendanceDetails studentAttendanceDetails);
        public bool RemoveAttendanceDetails(int StudentId);
    }
}
