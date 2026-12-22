using Day_16_LearnerProgress.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace Day_16_LearnerProgress.Migrations;

[DbContext(typeof(LearnerProgressDbContext))]
partial class LearnerProgressDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("Day_16_LearnerProgress.Models.Course", entity =>
        {
            entity.Property<int>("CourseId").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("CourseId"));
            entity.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            entity.Property<string>("Title").IsRequired().HasMaxLength(160).HasColumnType("nvarchar(160)");
            entity.HasKey("CourseId");
            entity.ToTable("Courses");
        });

        modelBuilder.Entity("Day_16_LearnerProgress.Models.Learner", entity =>
        {
            entity.Property<int>("LearnerId").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("LearnerId"));
            entity.Property<DateTime>("CreatedUtc").HasColumnType("datetime2");
            entity.Property<string>("Email").IsRequired().HasMaxLength(256).HasColumnType("nvarchar(256)");
            entity.Property<string>("FullName").IsRequired().HasMaxLength(120).HasColumnType("nvarchar(120)");
            entity.HasKey("LearnerId");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Learners");
        });

        modelBuilder.Entity("Day_16_LearnerProgress.Models.Enrollment", entity =>
        {
            entity.Property<int>("EnrollmentId").ValueGeneratedOnAdd().HasColumnType("int");
            SqlServerPropertyBuilderExtensions.UseIdentityColumn(entity.Property<int>("EnrollmentId"));
            entity.Property<DateTime>("EnrolledUtc").HasColumnType("datetime2");
            entity.Property<int>("CourseId").HasColumnType("int");
            entity.Property<int>("LearnerId").HasColumnType("int");
            entity.Property<decimal>("ProgressPercentage").HasPrecision(5, 2).HasColumnType("decimal(5,2)");
            entity.HasKey("EnrollmentId");
            entity.HasIndex("CourseId");
            entity.HasIndex("LearnerId", "CourseId").IsUnique();
            entity.ToTable("Enrollments");
        });

        modelBuilder.Entity("Day_16_LearnerProgress.Models.Enrollment", entity =>
        {
            entity.HasOne("Day_16_LearnerProgress.Models.Course", "Course")
                .WithMany("Enrollments")
                .HasForeignKey("CourseId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            entity.HasOne("Day_16_LearnerProgress.Models.Learner", "Learner")
                .WithMany("Enrollments")
                .HasForeignKey("LearnerId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            entity.Navigation("Course");
            entity.Navigation("Learner");
        });

        modelBuilder.Entity("Day_16_LearnerProgress.Models.Course", entity => entity.Navigation("Enrollments"));
        modelBuilder.Entity("Day_16_LearnerProgress.Models.Learner", entity => entity.Navigation("Enrollments"));
#pragma warning restore 612, 618
    }
}
