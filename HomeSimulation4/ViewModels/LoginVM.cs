using System.ComponentModel.DataAnnotations;

namespace HomeSimulation4.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username or Email is required.")]
        public string UsernameOrEmail { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
