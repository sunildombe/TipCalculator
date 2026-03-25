using System.ComponentModel.DataAnnotations;

namespace TipCalculator.Models;

public class TipRequest
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Bill amount must be greater than 0.")]
    public decimal BillAmount { get; set; }

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Tip percentage must be 0 or greater.")]
    public decimal TipPercentage { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Number of people must be at least 1.")]
    public int NumberOfPeople { get; set; }
}
