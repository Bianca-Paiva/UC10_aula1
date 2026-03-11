using Microsoft.EntityFrameworkCore;
using UC10_aula1.Model;

namespace UC10_aula1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuario { get; set; }

        public DbSet<Endereco> Endereco { get; set; }
    }
}
