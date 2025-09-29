using System;
using System.ComponentModel.DataAnnotations;

namespace PrescriptionApp.Models
{
    public class Prescription
    {
        public int PrescriptionId { get; set; }

        [Required(ErrorMessage = "Medication Name is required")]
        [Display(Name = "Medication Name")]
        public string MedicationName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Fill Status")]
        public string FillStatus { get; set; } = "New";

        [Required]
        [Range(0.0, 100000.0, ErrorMessage = "Cost must be a positive number")]
        public double Cost { get; set; }

        [Required]
        [Display(Name = "Request Date")]
        public DateTime RequestTime { get; set; }

        // Slug for cleaner URLs (optional)
        public string Slug => $"{PrescriptionId}-{MedicationName?.ToLower().Replace(' ', '-') }";
    }
}
