

using Microsoft.EntityFrameworkCore;
using WebMvc_AppService.Models;

namespace WebMvc_AppService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Student> students { get; set; }
    }
}
