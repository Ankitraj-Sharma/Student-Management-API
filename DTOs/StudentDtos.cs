using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs
{
    public class CreateStudentDto
    {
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
    }

    public class UpdateStudentDto
    {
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

        public bool IsActive { get; set; } = true;
    }

    public class StudentStatsDto
    {
        public int TotalStudents { get; set; }
        public int ActiveStudents { get; set; }
        public decimal AverageCGPA { get; set; }
        public decimal HighestCGPA { get; set; }
        public int TotalDepartments { get; set; }
        public Dictionary<string, int> DepartmentBreakdown { get; set; } = new();
    }
}
