using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enrollment Number is required.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "Enrollment Number must be between 5 and 20 characters.")]
        public string EnrollmentNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full Name must be between 2 and 100 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "Semester is required.")]
        [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
        public int Semester { get; set; }

        [Required(ErrorMessage = "CGPA is required.")]
        [Range(0.0, 10.0, ErrorMessage = "CGPA must be between 0.0 and 10.0.")]
        public decimal CGPA { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Today;

        public bool IsActive { get; set; } = true;
    }
}
