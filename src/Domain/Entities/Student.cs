using System;
using System.Collections.Generic;

namespace Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public StudentProfile? Profile { get; set; }
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public bool IsDeleted { get; set; } = false;
    }
}
