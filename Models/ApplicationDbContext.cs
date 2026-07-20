using Microsoft.EntityFrameworkCore;
 
namespace TesteSite.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
 
        // Esta linha vai dar origem à tabela "Equipamentos" na base de dados
        public DbSet<Equipamento> Equipamentos { get; set; }
    }
}