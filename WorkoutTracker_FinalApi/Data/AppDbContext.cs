using Microsoft.EntityFrameworkCore;
using WorkoutTracker_FinalApi.Models;

namespace WorkoutTracker_FinalApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Workout> Workouts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Workout>()
                .HasOne(w => w.User)
                .WithMany(u => u.Workouts)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Workout>()
                .HasOne(w => w.Category)
                .WithMany(c => c.Workouts)
                .HasForeignKey(w => w.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Chest", Description = "Upper body pushing exercises" },
                new Category { Id = 2, Name = "Back", Description = "Upper body pulling exercises" },
                new Category { Id = 3, Name = "Legs", Description = "Lower body strength exercises" },
                new Category { Id = 4, Name = "Cardio", Description = "Endurance and heart rate exercises" }
            );
        }
    }
}