using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSequel.Model.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="UserName cannot be null")]
        public string userName {  get; set; }

        [Required(ErrorMessage = "Password cannot be null")]
        public string password { get; set; }
    }
}
