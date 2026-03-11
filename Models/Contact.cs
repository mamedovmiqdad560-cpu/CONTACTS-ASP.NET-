using System.ComponentModel.DataAnnotations;

namespace CONTACTS_.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Lastname is required")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string Number { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        public string? PhotoPath { get; set; }
        public string? SearchText { get; set; }
    }
}