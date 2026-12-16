using CheckCantina.Web.Models.DTOs;
using CheckCantina.Web.Models.Entities;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Interfaces;

namespace CheckCantina.Web.Services.Implementations;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly ICantinaRepository _cantinaRepository;

    public ReviewService(IReviewRepository reviewRepository, ICantinaRepository cantinaRepository)
    {
        _reviewRepository = reviewRepository;
        _cantinaRepository = cantinaRepository;
    }

    public async Task<ServiceResult> AddReviewAsync(
        CreateReviewDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (!await _cantinaRepository.ExistsAsync(dto.CantinaId, cancellationToken))
        {
            return ServiceResult.Fail("Cantina specificată nu există.");
        }

        if (!IsValidRating(dto.FoodRating) || !IsValidRating(dto.StaffRating) ||
            !IsValidRating(dto.ExperienceRating) || !IsValidRating(dto.HallRating))
        {
            return ServiceResult.Fail("Toate cele 4 categorii de rating trebuie să fie între 1 și 5 stele.");
        }

        var review = new Review
        {
            CantinaId = dto.CantinaId,
            AuthorName = dto.AuthorName.Trim(),
            FoodRating = dto.FoodRating,
            StaffRating = dto.StaffRating,
            ExperienceRating = dto.ExperienceRating,
            HallRating = dto.HallRating,
            Comment = dto.Comment.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review, cancellationToken);
        return ServiceResult.Ok();
    }

    private static bool IsValidRating(int rating) => rating >= 1 && rating <= 5;
}
