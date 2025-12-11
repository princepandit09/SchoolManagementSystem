using System.ComponentModel.DataAnnotations;

namespace SchoolAttendanceManagement.Model
{
    public class StudentAttendanceDetails
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double AttendencePercentage { get; set; }
    }
}
