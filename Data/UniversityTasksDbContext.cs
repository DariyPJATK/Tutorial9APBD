using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Data;

public partial class UniversityTasksDbContext : DbContext
{
    public UniversityTasksDbContext(DbContextOptions<UniversityTasksDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; } = null!;
    public virtual DbSet<Course> Courses { get; set; } = null!;
    public virtual DbSet<Enrollment> Enrollments { get; set; } = null!;
    public virtual DbSet<Assignment> Assignments { get; set; } = null!;
    public virtual DbSet<Submission> Submissions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");

            entity.HasKey(e => e.StudentId);

            entity.HasIndex(e => e.IndexNumber).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.IndexNumber).HasMaxLength(20);
            entity.Property(e => e.FirstName).HasMaxLength(80);
            entity.Property(e => e.LastName).HasMaxLength(80);
            entity.Property(e => e.Email).HasMaxLength(160);
            entity.Property(e => e.EnrollmentDate).HasColumnType("date");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasMany(e => e.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasMany(e => e.Submissions)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");

            entity.HasKey(e => e.CourseId);

            entity.HasIndex(e => e.Code).IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(160);
            entity.Property(e => e.Credits);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasCheckConstraint("CK_Courses_Credits", "[Credits] BETWEEN 1 AND 10");

            entity.HasMany(e => e.Enrollments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasMany(e => e.Assignments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.ToTable("Enrollments");

            entity.HasKey(e => e.EnrollmentId);

            entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            entity.HasIndex(e => e.CourseId);

            entity.Property(e => e.EnrolledAt).HasColumnType("date");
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasCheckConstraint("CK_Enrollments_Status", "[Status] IN (N'Active', N'Completed', N'Dropped')");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.ToTable("Assignments");

            entity.HasKey(e => e.AssignmentId);

            entity.HasIndex(e => e.CourseId);
            entity.HasIndex(e => e.DueDate);

            entity.Property(e => e.Title).HasMaxLength(160);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.DueDate).HasColumnType("datetime2");
            entity.Property(e => e.MaxPoints);
            entity.Property(e => e.IsPublished).HasDefaultValue(false);

            entity.HasCheckConstraint("CK_Assignments_MaxPoints", "[MaxPoints] > 0");

            entity.HasMany(e => e.Submissions)
                .WithOne(e => e.Assignment)
                .HasForeignKey(e => e.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Submission>(entity =>
        {
            entity.ToTable("Submissions");

            entity.HasKey(e => e.SubmissionId);

            entity.HasIndex(e => e.StudentId);
            entity.HasIndex(e => e.AssignmentId);
            entity.HasIndex(e => e.Status);

            entity.HasIndex(e => new { e.AssignmentId, e.StudentId }).IsUnique();

            entity.Property(e => e.RepositoryUrl).HasMaxLength(300);
            entity.Property(e => e.SubmittedAt).HasColumnType("datetime2");
            entity.Property(e => e.Feedback).HasMaxLength(1000);
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasCheckConstraint("CK_Submissions_Status", "[Status] IN (N'Submitted', N'Late', N'Graded')");
            entity.HasCheckConstraint("CK_Submissions_Score", "[Score] IS NULL OR [Score] >= 0");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
