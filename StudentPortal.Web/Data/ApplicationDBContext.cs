using Microsoft.EntityFrameworkCore;
using StudentPortal.Web.Models.Entities;

namespace StudentPortal.Web.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): base(options)
        {
            
        }

        //DB Set is collection of particular type for eg.Student
        public DbSet<Student> Students { get; set; } //this is the table we expect to create in student portal DB
    }
}
