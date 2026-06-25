using System.ComponentModel.DataAnnotations;

namespace StudentsEFRelations.Models
{
    public class Major
    {
        [Key]
        public int MajorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

       
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}