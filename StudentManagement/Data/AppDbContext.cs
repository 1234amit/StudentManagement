using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;   // <-- StudentManagement, not StudentMgmt

namespace StudentManagement.Data  // <-- match project root
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
    }
}
