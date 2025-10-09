using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SurveyBE.Models;

namespace SurveyBE.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Survey> Surveys { get; set; } = null!;
        public DbSet<SurveyItem> SurveyItems { get; set; } = null!;
        public DbSet<ItemDetail> ItemDetails { get; set; } = null!;
        public DbSet<Activity> Activities { get; set; } = null!;
        public DbSet<ActivityItem> ActivityItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SurveyItem>()
                .HasMany(si => si.ItemDetails)
                .WithOne(id => id.SurveyItem)
                .HasForeignKey(id => id.ItemId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Activity>()
                .Property(a => a.ActivityOption)
                .HasConversion<string>();

            modelBuilder.Entity<Activity>()
                .Property(a => a.ActivityType)
                .HasConversion<string>();

            modelBuilder.Entity<Activity>()
                .HasMany(a => a.ActivityItems)
                .WithOne(i => i.Activity)
                .HasForeignKey(i => i.ActivityId);


            base.OnModelCreating(modelBuilder);
        }
    }
}
