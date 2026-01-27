using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCHOOL_PROJECT.Models
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [MinLength(5)]
        [MaxLength(50)]
        public string StudentName { get; set; }
        public bool IsActive { get; set; }
        [Range(5, 18)]
        public int StudentAge { get; set; }
        public string PhotoName { get; set; }



    }
}
