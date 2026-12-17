using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorPagesDemo.Pages;

public class BmiModel : PageModel
{
    [BindProperty]
    [Required]
    [Range(1.0, 500.0)]
    public double? Weight { get; set; }

    [BindProperty]
    [Required]
    [Range(0.3, 2.8)]
    public double? Height { get; set; }

    public double? Result { get; private set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        double h = Height!.Value;
        Result = Weight!.Value / (h * h);
        return Page();
    }
}
