using System.ComponentModel.DataAnnotations;

namespace ToDoNew.Models.DTO
{
    public class LoginView
    {
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public required string Password { get; set; } = string.Empty;
    }
}

