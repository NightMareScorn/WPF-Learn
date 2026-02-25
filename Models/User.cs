using System.ComponentModel.DataAnnotations;

namespace WPF_Learn.Models
{
    public class User
    {
        [Key]
        public int Id {  get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string LastName {  get; set; }

        public string FirstName { get; set; }
    }
}
