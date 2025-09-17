using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace prodynamic_project.Models
{
    [Table("mst_subject")]
    public class Subject
    {

        [Key]
        public int SubjectKey { get; set; }

        [Required]
        public string SubjectName { get; set; }

       // public ICollection<Student> Students { get; set; }
    }
}
