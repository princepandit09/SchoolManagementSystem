using Microsoft.AspNetCore.Mvc;
using StudentAddmissionManagement.Model;
using StudentAddmissionManagement.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace StudentAddmissionManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentAddmissionController : ControllerBase
    {
        private readonly IAddmissionService _addmissionService;

        public StudentAddmissionController(IAddmissionService addmissionService)
        {
            _addmissionService = addmissionService;
        }

        [HttpGet("GetStudentsAddmissionDetails")]
        public IActionResult GetStudentsAddmissionDetails()
        {
            var data = _addmissionService.GetStudentsAddmisionDetails();
            if (data.Any())
            {
                return Ok(new { data, message = "Students Addmission Details fetched successfully" });
            }
            return NotFound(new { message = "No records found" });
        }

        [HttpGet("GetStudentAddmissionDetailsById")]
        public IActionResult GetStudentAddmissionDetailsById(int StudentId)
        {
            var data = _addmissionService.GetAddmisionDetailsByStudentId(StudentId);
            if (data != null)
            {
                return Ok(new { data, message = "Student Addmission Details fetched successfully" });
            }
            return NotFound(new { message = "No records found" });
        }

        [HttpPost("SaveAddmissionDetails")]
        public IActionResult SaveAddmissionDetails([FromBody] StudentAddmissionDetails studentAddmissionDetails)
        {
            if (ModelState.IsValid)
            {
                if (_addmissionService.SaveAddmisionDetails(studentAddmissionDetails))
                   return Ok(new { message = "Student Addmission Details saved successfully" });
                else
                    return BadRequest(new { message = "Failed to save Student Addmission Details" });
            }
            return BadRequest(new { message = "Please provide valid Student Addmission Details" });
        }

        [HttpDelete("RemoveAddmissionDetails/{StudentId}")]
        public void RemoveAddmissionDetails(int StudentId)
        {
            if(_addmissionService.RemoveAddmisionDetails(StudentId))
                Ok(new { message = "Student Addmission Details removed successfully" });
            else
                NotFound(new { message = "Failed to remove Student Addmission Details" });
        }
    }
}
