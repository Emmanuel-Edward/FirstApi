using System;
using System.ComponentModel.DataAnnotations;

namespace FirstApi.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(16, 60, ErrorMessage = "Age must be between 16 and 60 years")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Course name must be between 2 and 100 characters")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Enrollment Date is required")]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; }
    }
}
