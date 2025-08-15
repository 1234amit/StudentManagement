using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models   // <-- match project root
{
    
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string FirstName { get; set; } = "";

        [Required, StringLength(80)]
        public string LastName { get; set; } = "";

        [Required, EmailAddress, StringLength(120)]
        public string Email { get; set; } = "";

        [Range(0, 150)]
        public int Age { get; set; }
    }
}
