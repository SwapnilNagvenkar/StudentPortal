using System.ComponentModel.DataAnnotations; // Required for validation tags

namespace StudentPortal.Web.Models
{
    public class AddStudentViewModel
    {
        [Required(ErrorMessage = "Name is required")] // Error message if left empty
        [StringLength(50, MinimumLength = 2)] // Name must be 2-50 characters
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")] // Validates '@' and '.'
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string Phone { get; set; }
        public bool Subscribed { get; set; }
    }
}
