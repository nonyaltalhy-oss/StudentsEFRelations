using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsEFRelations.Models
{
    public class StudentDetails
    {
        [Key]
        [ForeignKey("Student")]
        public int StudentId { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        public string Address { get; set; }

     
        public virtual Student Student { get; set; }
    }
}