using Microsoft.EntityFrameworkCore;
using RacingBroadcastTools.Domain.Overlays;
using RacingBroadcastTools.Domain.Players;

namespace RacingBroadcastTools.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public static readonly string DataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RacingBroadcastTools");
        public static readonly string DatabasePath = Path.Combine(DataDirectory, "racingBroadcastTools.db");

        public AppDbContext() : base()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        { 
        }

        public DbSet<Player> Players { get; set; }
        public DbSet<Overlay> Overlays { get; set; }
        public DbSet<Widget> Widgets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Directory.CreateDirectory(DataDirectory);
            optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
        }
    }
}
