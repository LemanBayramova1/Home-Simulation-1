using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.ViewModels
{
    public class RegisterVm
    {
        [Required(ErrorMessage = "Username is required")]
        [
            StringLength(20, ErrorMessage = "Username must be max 20 character"),
            MinLength(2, ErrorMessage = "Username must be min 2 character")
        ]
        public string Username { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [
            StringLength(20, ErrorMessage = "Name must be max 20 character"),
            MinLength(2, ErrorMessage = "Name must be min 2 character")
        ]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        [
            StringLength(20, ErrorMessage = "Surname must be max 20 character"),
            MinLength(2, ErrorMessage = "Surname must be min 2 character")
        ]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email is valid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "ConfirmPassword is required")]
        [Compare("Password", ErrorMessage = "Password don't match")]
        public string ConfirmPassword { get; set; }
    }
}
