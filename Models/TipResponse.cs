namespace TipCalculator.Models;

public class TipResponse
{
    public decimal BillAmount { get; set; }
    public decimal TipPercentage { get; set; }
    public decimal TipAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PerPersonAmount { get; set; }
}
