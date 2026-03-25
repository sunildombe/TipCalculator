using TipCalculator.Models;

namespace TipCalculator.Services;

public class TipCalculatorService
{
    public TipResponse Calculate(TipRequest request)
    {
        var tipAmount = Math.Round(request.BillAmount * request.TipPercentage / 100m, 2);
        var totalAmount = request.BillAmount + tipAmount;
        var perPersonAmount = Math.Round(totalAmount / request.NumberOfPeople, 2);

        return new TipResponse
        {
            BillAmount = request.BillAmount,
            TipPercentage = request.TipPercentage,
            TipAmount = tipAmount,
            TotalAmount = totalAmount,
            PerPersonAmount = perPersonAmount
        };
    }
}
