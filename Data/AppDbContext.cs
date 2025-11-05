using Microsoft.EntityFrameworkCore;
using musicdex.Models;

namespace musicdex.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt)
        {
        }

        public DbSet<Genero> Generos { get; set; }
        public DbSet<Musica> Musicas { get; set; }
       
    }
}