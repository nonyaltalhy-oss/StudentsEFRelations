using System.ComponentModel.DataAnnotations;

namespace StudentsEFRelations.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Credits { get; set; }

        public string Type { get; set; }

        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}