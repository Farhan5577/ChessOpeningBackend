using Microsoft.EntityFrameworkCore;
using ChessOpeningAPI.models;

namespace ChessOpeningAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        }

    public DbSet<ProfilPemain> Pemains { get; set; }
    }
}
