using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

public class LoanModel : PageModel
{
    [BindProperty, Required]
    [Range(100.0, 10000000.0)]
    public decimal? Principal { get; set; }

    [BindProperty, Required]
    [Range(0.0, 30.0)]
    public double? AnnualRate { get; set; }

    [BindProperty, Required, Range(1, 40)]
    public int? Years { get; set; }

    public decimal? Monthly { get; private set; }
    public decimal Total { get; private set; }
    public decimal Interest { get; private set; }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        decimal p = Principal!.Value;
        int n = Years!.Value * 12;
        double r = AnnualRate!.Value / 1200.0;
        decimal payment;

        if (r < 0.00000001)
            payment = p / n;
        else
        {
            double factor = r /
                (1 - Math.Pow(1 + r, -n));
            payment = p * (decimal)factor;
        }

        Monthly = Math.Round(payment, 2);
        Total = Math.Round(payment * n, 2);
        Interest = Total - p;
        return Page();
    }
}
