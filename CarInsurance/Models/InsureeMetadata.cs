using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CarInsurance.Models
{
    public class InsureeMetadata
    {
        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50, ErrorMessage = "First Name cannot be longer than 50 characters")]
        public string FirstName { get; set; }


        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50, ErrorMessage = "Last Name cannot be longer than 50 characters")]
        public string LastName { get; set; }

        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email Address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string EmailAddress { get; set; }


        [Display(Name = "Date of Birth")]
        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public System.DateTime DateOfBirth { get; set; }

        [Display(Name = "Car Year")]
        [Required(ErrorMessage = "Car Year is required")]

        public int CarYear { get; set; }

        [Display(Name = "Car Make")]    
        [Required(ErrorMessage = "Car Make is required")]
        public string CarMake { get; set; }

        [Display(Name = "Car Model")]
        [Required(ErrorMessage = "Car Model is required")]

        public string CarModel { get; set; }

        [Display(Name = "DUI")]
        public bool DUI { get; set; }

        [Display(Name = "Number of Speeding Tickets")]
        [Range(0, int.MaxValue, ErrorMessage = "Speeding Tickets must be a non-negative number")]
        public int SpeedingTickets { get; set; }


        [Display(Name = "Full Coverage")]
        public bool CoverageType { get; set; }


        public decimal? Quote { get; set; }
           
    }
}