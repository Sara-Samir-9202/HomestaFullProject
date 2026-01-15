using MediatR;
using HomeFinish.Application.Review.DTOs;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Application.Review.Queries.Handlers
{
    public class GetReviewsByUserQueryHandler
     : IRequestHandler<GetReviewsByUserQuery, IEnumerable<ReviewResponseDto>>
    {
        private readonly IReviewRepository _repo;

        public GetReviewsByUserQueryHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ReviewResponseDto>> Handle(GetReviewsByUserQuery request, CancellationToken cancellationToken)
        {
            var reviews = await _repo.GetByUserIdAsync(request.UserId);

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
