using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace NiceRestaurant.Models
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<MasterAbout> MasterAbout { get; set; }

        public DbSet<MasterAboutUs> MasterAboutUs { get; set; }
        
        public DbSet<MasterBookTable> MasterBookTable { get; set; }

        public DbSet<MasterCategoryMenu> MasterCategoryMenu { get; set; }

        public DbSet<MasterChef> MasterChef { get; set; }

        public DbSet<MasterChefSpecials> MasterChefSpecials { get; set; }
        
        public DbSet<MasterContactUs> MasterContactUs { get; set; }

        public DbSet<MasterContactUsInformation> MasterContactUsInformation { get; set; }

        public DbSet<MasterCounting> MasterCounting { get; set; }

        public DbSet<MasterEvents> MasterEvents { get; set; }

        public DbSet<MasterEventsImages> MasterEventsImages { get; set; }

        public DbSet<MasterFeatures> MasterFeatures { get; set; }

        public DbSet<MasterFindUs> MasterFindUs { get; set; }

        public DbSet<MasterItemMenu> MasterItemMenu { get; set; }

        public DbSet<MasterMenu> MasterMenu { get; set; }

        public DbSet<MasterOurServices> MasterOurServices { get; set; }

        public DbSet<MasterSlider> MasterSlider { get; set; }

        public DbSet<MasterSocialMedium> MasterSocialMedium { get; set; }

        public DbSet<MasterUpcomingEvents> MasterUpcomingEvents { get; set; }

        public DbSet<MasterUsefullLinks> MasterUsefullLinks { get; set; }

        public DbSet<MasterWhatPeopleSay> MasterWhatPeopleSay { get; set; }

        public DbSet<SystemSetting> SystemSetting { get; set; }

        public DbSet<TransactionBookTable> TransactionBookTable { get; set; }

        public DbSet<TransactionContactUs> TransactionContactUs { get; set; }
    }
}
