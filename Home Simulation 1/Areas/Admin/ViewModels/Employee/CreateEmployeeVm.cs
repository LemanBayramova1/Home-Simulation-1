using System.ComponentModel.DataAnnotations;

namespace Home_Simulation_1.Areas.Admin.ViewModels.Employee
{
    public class CreateEmployeeVm
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters long")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Surname must be 2-100 characters long")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Position is required")]
        public int PositionId { get; set; }

        [Required(ErrorMessage = "ImageFile is required")]
        public IFormFile? ImageFile { get; set; }
    }
}
