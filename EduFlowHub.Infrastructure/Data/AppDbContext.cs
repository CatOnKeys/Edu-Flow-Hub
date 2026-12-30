using EduFlowHub.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduFlowHub.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<LessonMaterial> LessonMaterials { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LessonMaterial>().OwnsOne(material => material.FileInfo);

            modelBuilder.Entity<Course>()
                .HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(course => course.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Enrollment>(enrollment =>
            {
                enrollment.ToTable("CourseIdentityUser");

                enrollment.HasKey(item => new { item.CourseId, item.StudentId });

                enrollment.Property(item => item.StudentId)
                    .HasColumnName("StudentsId");

                enrollment.HasIndex(item => item.StudentId);

                enrollment.HasOne<Course>()
                    .WithMany()
                    .HasForeignKey(item => item.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);

                enrollment.HasOne<IdentityUser>()
                    .WithMany()
                    .HasForeignKey(item => item.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}


