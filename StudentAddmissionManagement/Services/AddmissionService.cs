using StudentAddmissionManagement.Data;
using StudentAddmissionManagement.Model;

namespace StudentAddmissionManagement.Services
{
    public class AddmissionService: IAddmissionService
    {
        public AddmissionDBContext _AddmissionDBContext { get; }
        public AddmissionService(AddmissionDBContext addmissionDBContext)
        {
            _AddmissionDBContext = addmissionDBContext;
        }

        public List<StudentAddmissionDetails> GetStudentsAddmisionDetails()
        {
            return _AddmissionDBContext.AddmissionDetails.ToList();
            // Implementation will go here in the future
        }
        public StudentAddmissionDetails? GetAddmisionDetailsByStudentId(int StudentId)
        {
            return _AddmissionDBContext.AddmissionDetails.FirstOrDefault(x=> x.StudentId == StudentId);
            // Implementation will go here in the future
        }
        public bool SaveAddmisionDetails(StudentAddmissionDetails studentAddmissionDetails)
        {
            StudentAddmissionDetails existingStudentAddmissionDetails = _AddmissionDBContext.AddmissionDetails.FirstOrDefault(x => x.StudentId == studentAddmissionDetails.StudentId);
            if (existingStudentAddmissionDetails != null)
            {
                existingStudentAddmissionDetails.StudentName = studentAddmissionDetails.StudentName;
                existingStudentAddmissionDetails.StudentClass = studentAddmissionDetails.StudentClass;
                existingStudentAddmissionDetails.AddmissionInCharge = studentAddmissionDetails.AddmissionInCharge;
                existingStudentAddmissionDetails.StudentAddress = studentAddmissionDetails.StudentAddress;
                existingStudentAddmissionDetails.DateOfAddmission = studentAddmissionDetails.DateOfAddmission;
                _AddmissionDBContext.Update(existingStudentAddmissionDetails);
            }
            else
            {
                studentAddmissionDetails.StudentId = 0;
                _AddmissionDBContext.Add(studentAddmissionDetails);
            }
            var result = _AddmissionDBContext.SaveChanges();
            return result>0 ? true : false;
        }
        public bool RemoveAddmisionDetails(int StudentId)
        {
            var studentAddmissionDetails = _AddmissionDBContext.AddmissionDetails.FirstOrDefault(x => x.StudentId == StudentId);
            if (studentAddmissionDetails != null)
            {
                _AddmissionDBContext.Remove(studentAddmissionDetails);
                var result = _AddmissionDBContext.SaveChanges();
                return result > 0 ? true : false;
            }
            else
                return false;
        }
    }
}
