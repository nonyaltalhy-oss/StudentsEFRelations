using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsEFRelations.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        
        public int? MajorId { get; set; }
        [ForeignKey("MajorId")]
        public virtual Major Major { get; set; }

       
        public int? MentorId { get; set; }
        [ForeignKey("MentorId")]
        public virtual Student Mentor { get; set; }

      
        public virtual ICollection<Student> Mentees { get; set; } = new List<Student>();

      
        public virtual StudentDetails StudentDetails { get; set; }

       
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}