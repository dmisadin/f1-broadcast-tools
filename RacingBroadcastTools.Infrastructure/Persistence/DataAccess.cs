using Microsoft.EntityFrameworkCore;

namespace RacingBroadcastTools.Infrastructure.Persistence
{
    public static class DataAccess
    {
        public static async Task InitializeAndMigrateDatabase()
        {
            using var db = new AppDbContext();
            await db.Database.MigrateAsync();
        }
    }
}
