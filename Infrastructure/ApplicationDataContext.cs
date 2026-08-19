using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Reflection.Emit;

namespace Infrastructure
{
    public class ApplicationDataContext : DbContext
    {
        public ApplicationDataContext(
            DbContextOptions<ApplicationDataContext> options)
            : base(options)
        {
        }

        public DbSet<College> Colleges { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }

        public DbSet<DepartmentSemesterRegistration>
            DepartmentSemesterRegistrations { get; set; }

        public DbSet<DepartmentCoursePlan>
            DepartmentCoursePlans { get; set; }

        public DbSet<Prerequisite> Prerequisites { get; set; }

        public DbSet<CourseSection> CourseSections { get; set; }
        public DbSet<TimeSlot> TimeSlots { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<CourseRegistration>
            CourseRegistrations { get; set; }

        public DbSet<CourseHistory>
            CourseHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Department + Semester must be unique
            modelBuilder.Entity<DepartmentSemesterRegistration>()
                .HasIndex(dsr => new
                {
                    dsr.DepartmentId,
                    dsr.SemesterId
                })
                .IsUnique();

            // Department + Course must be unique
            modelBuilder.Entity<DepartmentCoursePlan>()
                .HasIndex(dcp => new
                {
                    dcp.DepartmentId,
                    dcp.CourseId
                })
                .IsUnique();

            // Course1 + Course2 must be unique
            modelBuilder.Entity<Prerequisite>()
                .HasIndex(p => new
                {
                    p.Course1Id,
                    p.Course2Id
                })
                .IsUnique();

            // Course1 relationship
            modelBuilder.Entity<Prerequisite>()
                .HasOne(p => p.Course1)
                .WithMany()
                .HasForeignKey(p => p.Course1Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Course2 relationship
            modelBuilder.Entity<Prerequisite>()
                .HasOne(p => p.Course2)
                .WithMany()
                .HasForeignKey(p => p.Course2Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Student + Course + Semester must be unique
            modelBuilder.Entity<CourseHistory>()
                .HasIndex(ch => new
                {
                    ch.StudentId,
                    ch.CourseId,
                    ch.SemesterId
                })
                .IsUnique();

            // Student + CourseSection must be unique
            modelBuilder.Entity<CourseRegistration>()
                .HasIndex(cr => new
                {
                    cr.StudentId,
                    cr.CourseSectionId
                })
                .IsUnique();
        }
    }
}