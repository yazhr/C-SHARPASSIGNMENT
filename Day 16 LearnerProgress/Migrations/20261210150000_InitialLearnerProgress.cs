using Day_16_LearnerProgress.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Day_16_LearnerProgress.Migrations;

[DbContext(typeof(LearnerProgressDbContext))]
[Migration("20261210150000_InitialLearnerProgress")]
public partial class InitialLearnerProgress : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Courses",
            columns: table => new
            {
                CourseId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Courses", x => x.CourseId));

        migrationBuilder.CreateTable(
            name: "Learners",
            columns: table => new
            {
                LearnerId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                CreatedUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Learners", x => x.LearnerId));

        migrationBuilder.CreateTable(
            name: "Enrollments",
            columns: table => new
            {
                EnrollmentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LearnerId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                EnrolledUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                ProgressPercentage = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Enrollments", x => x.EnrollmentId);
                table.ForeignKey("FK_Enrollments_Courses_CourseId", x => x.CourseId, "Courses", "CourseId", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_Enrollments_Learners_LearnerId", x => x.LearnerId, "Learners", "LearnerId", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "IX_Enrollments_CourseId", table: "Enrollments", column: "CourseId");
        migrationBuilder.CreateIndex(name: "IX_Enrollments_LearnerId_CourseId", table: "Enrollments", columns: new[] { "LearnerId", "CourseId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_Learners_Email", table: "Learners", column: "Email", unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Enrollments");
        migrationBuilder.DropTable(name: "Courses");
        migrationBuilder.DropTable(name: "Learners");
    }
}
