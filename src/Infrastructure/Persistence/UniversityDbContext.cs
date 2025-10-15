using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Persistence
{
    public class UniversityDbContext : DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Course> Courses => Set<Course>();

        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table names
            modelBuilder.Entity<Student>().ToTable("Students");
            modelBuilder.Entity<StudentProfile>().ToTable("StudentProfiles");
            modelBuilder.Entity<Department>().ToTable("Departments");
            modelBuilder.Entity<Course>().ToTable("Courses");

            // Primary keys by convention (Id)

            // 1-1 Student <-> Profile
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Profile)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentProfile>(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1-N Department -> Students
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Students)
                .WithOne(s => s.Department)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // N-N Student <-> Course (implicit join table)
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .UsingEntity(j => j.ToTable("StudentCourses"));

            // Global query filter for soft-delete
            modelBuilder.Entity<Student>().HasQueryFilter(s => !s.IsDeleted);

            // Seed some data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Computer Science" },
                new Department { Id = 2, Name = "Mathematics" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "Databases" },
                new Course { Id = 2, Title = "Algorithms" },
                new Course { Id = 3, Title = "Linear Algebra" }
            );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, FullName = "Alice Papadopoulou", DepartmentId = 1 },
                new Student { Id = 2, FullName = "John Doe", DepartmentId = 1 },
                new Student { Id = 3, FullName = "Maria Ioannou", DepartmentId = 2 }
            );

            modelBuilder.Entity<StudentProfile>().HasData(
                new StudentProfile { Id = 1, StudentId = 1, BirthDate = new DateTime(2000,1,1), Address = "Athens" },
                new StudentProfile { Id = 2, StudentId = 2, BirthDate = new DateTime(1999,5,20), Address = "Thessaloniki" }
            );

            // Many-to-many seed via join table (StudentCourses)
            modelBuilder.Entity("StudentCourse").HasData(); // placeholder - EF Core will create implicit table; seeding via explicit join requires the join entity type which we didn't define explicitly.
        }
    }
}
