using System;
using System.ComponentModel.DataAnnotations;

namespace InsuranceMVC.Models
{
    public class Insuree
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public int CarYear { get; set; }

        [Required]
        public string CarMake { get; set; } = string.Empty;

        [Required]
        public string CarModel { get; set; } = string.Empty;

        [Required]
        public bool DUI { get; set; }

        [Required]
        public int SpeedingTickets { get; set; }

        // CoverageType must be a string (e.g., "Full" or "Liability")
        [Required]
        public string CoverageType { get; set; } = string.Empty;

        public decimal Quote { get; set; }
    }
}
