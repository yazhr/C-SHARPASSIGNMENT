using Day_16_LearnerProgress.Models;
using Microsoft.EntityFrameworkCore;

namespace Day_16_LearnerProgress.Data;

public sealed class LearnerProgressDbContext(DbContextOptions<LearnerProgressDbContext> options) : DbContext(options)
{
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Learner>(entity =>
        {
            entity.ToTable("Learners");
            entity.HasKey(learner => learner.LearnerId);
            entity.Property(learner => learner.FullName).HasMaxLength(120).IsRequired();
            entity.Property(learner => learner.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(learner => learner.Email).IsUnique();
            entity.Property(learner => learner.CreatedUtc).HasColumnType("datetime2");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");
            entity.HasKey(course => course.CourseId);
            entity.Property(course => course.Title).HasMaxLength(160).IsRequired();
            entity.Property(course => course.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollments");
            entity.HasKey(enrollment => enrollment.EnrollmentId);
            entity.Property(enrollment => enrollment.EnrolledUtc).HasColumnType("datetime2");
            entity.Property(enrollment => enrollment.ProgressPercentage).HasPrecision(5, 2);
            entity.HasIndex(enrollment => new { enrollment.LearnerId, enrollment.CourseId }).IsUnique();
            entity.HasIndex(enrollment => enrollment.CourseId);
            entity.HasOne(enrollment => enrollment.Learner)
                .WithMany(learner => learner.Enrollments)
                .HasForeignKey(enrollment => enrollment.LearnerId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(enrollment => enrollment.Course)
                .WithMany(course => course.Enrollments)
                .HasForeignKey(enrollment => enrollment.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
