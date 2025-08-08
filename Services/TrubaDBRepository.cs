using Microsoft.EntityFrameworkCore;
using TrubaDure.Models;
namespace TrubaDure.Services
{
    public class TrubaDBRepository : DbContext
    {
        public DbSet<MusicModel> Songs { get; set; }
        public DbSet<VideoModel> Videos { get; set; }
        public TrubaDBRepository(DbContextOptions<TrubaDBRepository> options) : base(options)
        {
            Database.EnsureCreated();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MusicModel>(e => e.ToTable("Songs"));
            modelBuilder.Entity<VideoModel>(e => e.ToTable("Videos"));
            base.OnModelCreating(modelBuilder);
        }
    }
}
