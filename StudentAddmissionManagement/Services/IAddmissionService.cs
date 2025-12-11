using StudentAddmissionManagement.Model;

namespace StudentAddmissionManagement.Services
{
    public interface IAddmissionService
    {
        public List<StudentAddmissionDetails> GetStudentsAddmisionDetails();
        public StudentAddmissionDetails? GetAddmisionDetailsByStudentId(int StudentId);
        public bool SaveAddmisionDetails(StudentAddmissionDetails studentAddmissionDetails);
        public bool RemoveAddmisionDetails(int StudentId);
    }
}
