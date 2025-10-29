using Microsoft.EntityFrameworkCore;
using NoteApplication.Models.Entities;

namespace NoteApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options ) : base(options)
        {
            
        }

        public DbSet<Note> Notes { get; set; }
    }

}
