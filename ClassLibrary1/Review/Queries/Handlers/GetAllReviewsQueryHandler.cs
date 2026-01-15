using MediatR;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Application.Review.DTOs;



namespace HomeFinish.Application.Review.Queries.Handlers
{
    public class GetAllReviewsQueryHandler
    : IRequestHandler<GetAllReviewsQuery, IEnumerable<ReviewResponseDto>>
    {
        private readonly IReviewRepository _repo;

        public GetAllReviewsQueryHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ReviewResponseDto>> Handle(GetAllReviewsQuery request, CancellationToken cancellationToken)
        {
            var reviews = await _repo.GetAllWithIncludesAsync();

            return reviews.Select(r => new ReviewResponseDto
            {
                ReviewId = r.ReviewId,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                UserName = r.User?.UserName ?? "Unknown",
                ProductName = r.Product?.Name ?? "Unknown",
                StoreName = r.Store?.Name ?? "Unknown"
            });
        }
    }

}
