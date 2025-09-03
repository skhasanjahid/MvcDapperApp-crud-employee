using System.ComponentModel.DataAnnotations;

namespace MvcDapperApp.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        // Employee details
        [Required, StringLength(100)]
        public string Name { get; set; } = "";

        [EmailAddress]
        public string? Email { get; set; }

        [Display(Name = "Father Name")]
        public string? FatherName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        public string? Gender { get; set; }
        public string? Address { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public string? Nationality { get; set; }

        // Company details
        [DataType(DataType.Date)]
        [Display(Name = "Date of Join")]
        public DateTime? DateOfJoin { get; set; }

        [Display(Name = "Department")]
        [Required]
        public int DepartmentId { get; set; }

        public string? Designation { get; set; }

        // Financial details
        [Range(0, double.MaxValue)]
        public decimal? Salary { get; set; }

        [Display(Name = "Bank No")]
        public string? BankNo { get; set; }

        // For list view (JOIN)
        public string? DepartmentName { get; set; }
    }
}
