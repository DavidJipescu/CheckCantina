namespace CheckCantina.Web.Models.ViewModels;

/// <summary>
/// ViewModel standard pentru pagina de eroare.
/// </summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
