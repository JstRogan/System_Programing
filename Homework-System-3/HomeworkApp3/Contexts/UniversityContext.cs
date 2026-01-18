using Microsoft.EntityFrameworkCore;

namespace HomeworkApp3.Contexts;

public class UniversityContext : DbContext
{
    
    public DbSet<Student> Students { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=HomeworkApp3Db;Trusted_Connection=True;");
        
    }
    
    
}






    
