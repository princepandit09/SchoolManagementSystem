using Microsoft.AspNetCore.Mvc;
using SchoolAttendanceManagement.Model;
using SchoolAttendanceManagement.Services;


namespace SchoolAttendanceManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAttendanceController : ControllerBase
    {
        private readonly IAttendanceService _AttendanceService;

        public StudentAttendanceController(IAttendanceService AttendanceService)
        {
            _AttendanceService = AttendanceService;
        }

        [HttpGet("GetStudentsAttendanceDetails")]
        public IActionResult GetStudentsAttendanceDetails()
        {
            var data = _AttendanceService.GetStudentAttendanceDetails();
            if (data.Any())
            {
                return Ok(new { data, message = "Students Attendance Details fetched successfully" });
            }
            return NotFound(new { message = "No records found" });
        }

        [HttpGet("GetStudentAttendanceDetailsById")]
        public IActionResult GetStudentAttendanceDetailsById(int StudentId)
        {
            var data = _AttendanceService.GetAttendanceDetailsByStudentId(StudentId);
            if (data != null)
            {
                return Ok(new { data, message = "Student Attendance Details fetched successfully" });
            }
            return NotFound(new { message = "No records found" });
        }

        [HttpPost("SaveAttendanceDetails")]
        public IActionResult SaveAttendanceDetails([FromBody] StudentAttendanceDetails studentAttendanceDetails)
        {
            if (ModelState.IsValid)
            {
                if (_AttendanceService.SaveAttendanceDetails(studentAttendanceDetails))
                    return Ok(new { message = "Student Attendance Details saved successfully" });
                else
                    return BadRequest(new { message = "Failed to save Student Attendance Details" });
            }
            return BadRequest(new { message = "Please provide valid Student Attendance Details" });
        }

        [HttpDelete("RemoveAttendanceDetails/{StudentId}")]
        public void RemoveAttendanceDetails(int StudentId)
        {
            if (_AttendanceService.RemoveAttendanceDetails(StudentId))
                Ok(new { message = "Student Attendance Details removed successfully" });
            else
                NotFound(new { message = "Failed to remove Student Attendance Details" });
        }
    }
}
