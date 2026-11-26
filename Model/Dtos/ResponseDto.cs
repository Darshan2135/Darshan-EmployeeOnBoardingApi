using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSequel.Model.Dtos
{
    public class ResponseDto
    {
        public Guid id { get; set; }

        [Required(ErrorMessage = "Name is Required field")]
        [MinLength(4, ErrorMessage = "THe Minimun length of name is 4")]
        [MaxLength(20, ErrorMessage = "The Maximum Length is 20")]
        public string name { get; set; }

        [Required(ErrorMessage = " Department is Required field")]
        [MinLength(2, ErrorMessage = "THe Minimun length of name is 2")]
        [MaxLength(20, ErrorMessage = "The Maximum Length is 20")]
        public string department { get; set; }

        [Range(1000, 999999, ErrorMessage = "Salary should be between 1000 to 999999")]
        public double salary { get; set; }
    }
}
