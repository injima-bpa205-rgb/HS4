using System.ComponentModel.DataAnnotations;

namespace HomeSimulation4.Models
{
    public class Position:BaseEntity
    {

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
        public string Name { get; set; }
        public List<Employee> Employees { get; set; }
    }
}
