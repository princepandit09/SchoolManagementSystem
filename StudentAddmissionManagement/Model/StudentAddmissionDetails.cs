using System.ComponentModel.DataAnnotations;

namespace StudentAddmissionManagement.Model
{
    public class StudentAddmissionDetails
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentClass { get; set; }
        public string AddmissionInCharge { get; set; }
        public string StudentAddress { get; set; }
        public DateTime DateOfAddmission { get; set; }
    }
}
