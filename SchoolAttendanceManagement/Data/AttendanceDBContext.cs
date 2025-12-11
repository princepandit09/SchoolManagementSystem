using Microsoft.EntityFrameworkCore;
using SchoolAttendanceManagement.Model;

namespace SchoolAttendanceManagement.Data
{
    public class AttendanceDBContext:DbContext
    {
        public AttendanceDBContext(DbContextOptions<AttendanceDBContext> options):base(options) { }

        public DbSet<StudentAttendanceDetails> AttendanceDetails { get; set; }
    }
}
