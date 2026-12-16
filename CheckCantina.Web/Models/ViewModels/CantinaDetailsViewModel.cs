using CheckCantina.Web.Models.DTOs;

namespace CheckCantina.Web.Models.ViewModels;

/// <summary>
/// ViewModel compus pentru pagina de detalii a unei cantine (date + formulare de adăugare).
/// </summary>
public class CantinaDetailsViewModel
{
    public CantinaDetailDto Cantina { get; set; } = new();

    public CreateMenuItemDto NewMenuItem { get; set; } = new();

    public CreateReviewDto NewReview { get; set; } = new();
}
