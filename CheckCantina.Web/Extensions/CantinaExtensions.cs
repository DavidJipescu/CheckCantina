using CheckCantina.Web.Models.Entities;

namespace CheckCantina.Web.Extensions;

/// <summary>
/// Extension methods pentru calculul mediilor și metadatele categoriilor (OCP).
/// </summary>
public static class CantinaExtensions
{
    public static double CalculateOverallRating(this Review review)
    {
        ArgumentNullException.ThrowIfNull(review);
        return Math.Round((review.FoodRating + review.StaffRating + review.ExperienceRating + review.HallRating) / 4.0, 1);
    }

    public static double CalculateAverageRating(this Cantina cantina)
    {
        ArgumentNullException.ThrowIfNull(cantina);
        if (cantina.Reviews.Count == 0)
        {
            return 0.0;
        }

        return Math.Round(cantina.Reviews.Average(r => r.CalculateOverallRating()), 1);
    }

    public static double CalculateAverageCategoryRating(this Cantina cantina, Func<Review, int> selector)
    {
        ArgumentNullException.ThrowIfNull(cantina);
        ArgumentNullException.ThrowIfNull(selector);

        if (cantina.Reviews.Count == 0)
        {
            return 0.0;
        }

        return Math.Round(cantina.Reviews.Average(selector), 1);
    }

    public static string GetDisplayName(this MenuCategory category)
    {
        return category switch
        {
            MenuCategory.SupeCiorbe => "Supe / Ciorbe",
            MenuCategory.FelPrincipal => "Fel principal",
            MenuCategory.Garnituri => "Garnituri",
            MenuCategory.Desert => "Desert",
            _ => category.ToString()
        };
    }

    public static string GetIconClass(this MenuCategory category)
    {
        return category switch
        {
            MenuCategory.SupeCiorbe => "bi-cup-hot",
            MenuCategory.FelPrincipal => "bi-egg-fried",
            MenuCategory.Garnituri => "bi-basket2",
            MenuCategory.Desert => "bi-cake2",
            _ => "bi-list-ul"
        };
    }
}
