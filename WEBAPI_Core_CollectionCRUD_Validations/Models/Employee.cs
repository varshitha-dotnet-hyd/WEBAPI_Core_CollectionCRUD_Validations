using System.ComponentModel.DataAnnotations;

namespace WEBAPI_Core_CollectionCRUD_Validations.Models
{
    public class Employee
    {
        [Required(ErrorMessage = "Id is Mandatory")]
        public int Id { get; set; }


        [StringLength(30, MinimumLength =3, ErrorMessage ="Name should be between 3 to 30 letters")]
        public string Name { get; set; }
        public string Department { get; set; }


        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string MobileNumber { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Id")]
        public string Email { get; set; }
    }
}
