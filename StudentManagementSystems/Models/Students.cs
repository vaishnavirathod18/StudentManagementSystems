using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystems.Models
{
    public class Students
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string City { get; set; } = "";
    }
}