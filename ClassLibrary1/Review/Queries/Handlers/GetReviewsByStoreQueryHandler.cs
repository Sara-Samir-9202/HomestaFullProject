using MediatR;
using HomeFinish.Application.Review.DTOs;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Application.Review.Queries.Handlers
{
    public class GetReviewsByStoreQueryHandler
     : IRequestHandler<GetReviewsByStoreQuery, IEnumerable<ReviewResponseDto>>
    {
        private readonly IReviewRepository _repo;

        public GetReviewsByStoreQueryHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ReviewResponseDto>> Handle(GetReviewsByStoreQuery request, CancellationToken cancellationToken)
        {
            var reviews = await _repo.GetByStoreIdAsync(request.StoreId);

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
