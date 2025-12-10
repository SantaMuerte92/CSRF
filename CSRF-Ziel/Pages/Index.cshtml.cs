using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    [BindProperty]
    public TransferForm FormData { get; set; } = new();

    public string? SuccessMessage { get; private set; }

    public void OnGet()
    {
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        SuccessMessage = $"{FormData.Amount:N2} € wurden an {FormData.TargetAccount} überwiesen.";
    }
}

public class TransferForm
{
    [Required(ErrorMessage = "Bitte geben Sie Ihre Kontonummer ein.")]
    [StringLength(22, MinimumLength = 6, ErrorMessage = "Die Kontonummer muss zwischen 6 und 22 Zeichen lang sein.")]
    public string SourceAccount { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bitte geben Sie die Kontonummer des Empfängers ein.")]
    [StringLength(22, MinimumLength = 6, ErrorMessage = "Die Kontonummer muss zwischen 6 und 22 Zeichen lang sein.")]
    public string TargetAccount { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bitte geben Sie einen Betrag ein.")]
    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Der Betrag muss größer als 0 sein.")]
    [DataType(DataType.Currency)]
    public decimal Amount { get; set; }
}