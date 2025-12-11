using SchoolAttendanceManagement.Data;
using SchoolAttendanceManagement.Model;

namespace SchoolAttendanceManagement.Services
{
    public class AttendanceService : IAttendanceService 
    {
        public AttendanceDBContext _attendanceDBContext { get; }
        public AttendanceService(AttendanceDBContext attendanceDBContext)
        {
            _attendanceDBContext = attendanceDBContext;
        }

        public List<StudentAttendanceDetails> GetStudentAttendanceDetails()
        {
            return _attendanceDBContext.AttendanceDetails.ToList();
        }
        public StudentAttendanceDetails? GetAttendanceDetailsByStudentId(int StudentId)
        {
            return _attendanceDBContext.AttendanceDetails.FirstOrDefault(x => x.StudentId == StudentId);
        }
        public bool SaveAttendanceDetails(StudentAttendanceDetails studentAttendanceDetails)
        {
            StudentAttendanceDetails existingStudentAttendanceDetails = _attendanceDBContext.AttendanceDetails.FirstOrDefault(x => x.StudentId == studentAttendanceDetails.StudentId);
            if (existingStudentAttendanceDetails != null)
            {
                existingStudentAttendanceDetails.StudentName = studentAttendanceDetails.StudentName;
                existingStudentAttendanceDetails.AttendencePercentage = studentAttendanceDetails.AttendencePercentage;
                _attendanceDBContext.Update(existingStudentAttendanceDetails);
            }
            else
            {
                studentAttendanceDetails.StudentId = 0;
                _attendanceDBContext.Add(studentAttendanceDetails);
            }
            var result = _attendanceDBContext.SaveChanges();
            return result > 0 ? true : false;
        }
        public bool RemoveAttendanceDetails(int StudentId)
        {
            var studentAttendanceDetails = _attendanceDBContext.AttendanceDetails.FirstOrDefault(x => x.StudentId == StudentId);
            if (studentAttendanceDetails != null)
            {
                _attendanceDBContext.Remove(studentAttendanceDetails);
                var result = _attendanceDBContext.SaveChanges();
                return result > 0 ? true : false;
            }
            else
                return false;
        }
    }
}
