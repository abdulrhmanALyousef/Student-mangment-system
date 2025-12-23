using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TrackAttend.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Class is required")]
        [StringLength(50, ErrorMessage = "Class cannot exceed 50 characters")]
        public required string Class { get; set; }

        [Required(ErrorMessage = "Contact info is required")]
        [StringLength(20, ErrorMessage = "Contact info cannot exceed 20 characters")]
        public required string ContactInfo { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property for courses
        public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}

