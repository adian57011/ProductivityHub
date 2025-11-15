using Microsoft.EntityFrameworkCore;
using ProductivityHub.Infrastructure.Entities;

namespace ProductivityHub.Infrastructure.Contexts
{
    public class ProductivityHubContext : DbContext
    {
        public ProductivityHubContext(DbContextOptions<ProductivityHubContext>options) : base(options) { }


        // Db Sets list here //

        public DbSet<Activity> Activities { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Activity>(e =>
            {
                e.HasKey(e => e.Id);

                e.Property(e => e.ActivityName)
                .IsRequired()
                .HasMaxLength(150);

                e.Property(e => e.Status)
                .HasDefaultValue(false);
            });
        }

        
    }
}
