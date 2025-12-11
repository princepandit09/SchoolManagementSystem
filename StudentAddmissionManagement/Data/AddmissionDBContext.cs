using Microsoft.EntityFrameworkCore;
using StudentAddmissionManagement.Model;

namespace StudentAddmissionManagement.Data
{
    public class AddmissionDBContext:DbContext
    {
        public AddmissionDBContext(DbContextOptions<AddmissionDBContext> dbContextOptions):base(dbContextOptions)
        {
            
        }

        public DbSet<StudentAddmissionDetails> AddmissionDetails { get; set; }
    }
}
