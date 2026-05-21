using System.ComponentModel.DataAnnotations;

namespace FinanceAI.Models
{
    public class SinavForm
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        [Required]
        public string City { get; set; }

        public string Phone { get; set; }
    }
}