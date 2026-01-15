using MediatR;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Application.Review.DTOs;


namespace HomeFinish.Application.Review.Queries.Handlers
{
    public class GetReviewByIdQueryHandler
     : IRequestHandler<GetReviewByIdQuery, ReviewResponseDto?>
    {
        private readonly IReviewRepository _repo;

        public GetReviewByIdQueryHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReviewResponseDto?> Handle(GetReviewByIdQuery request, CancellationToken cancellationToken)
        {
            var review = await _repo.GetByIdWithIncludesAsync(request.ReviewId);
            if (review == null)
                return null;

            return new ReviewResponseDto
            {
                ReviewId = review.ReviewId,
                Comment = review.Comment,
                Rating = review.Rating,
                ReviewDate = review.ReviewDate,
                UserName = review.User?.UserName ?? "Unknown",
                ProductName = review.Product?.Name ?? "Unknown",
                StoreName = review.Store?.Name ?? "Unknown"
            };
        }
    }

}
