using System;

namespace Domain.Entities
{
    public class StudentProfile
    {
        public int Id { get; set; }
        public DateTime BirthDate { get; set; }
        public string Address { get; set; } = null!;
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;
    }
}
