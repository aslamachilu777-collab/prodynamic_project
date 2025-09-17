using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace prodynamic_project.Models
{
    public class Student
    {
        [Key]
        public int StudentKey { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Please select a Subject")]
        public int SubjectKey { get; set; }

        [ForeignKey("SubjectKey")]
        public Subject Subject { get; set; }


        [Required(ErrorMessage = "Grade is required")]
        [Range(0, 100, ErrorMessage = "Grade must be between 0 and 100")]
        public int Grade { get; set; }

        [NotMapped]
        public string Remarks => Grade >= 75 ? "PASS" : "FAIL";
    }
}
