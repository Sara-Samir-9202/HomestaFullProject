using MediatR;
using HomeFinish.Application.Review.DTOs;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Application.Review.Queries.Handlers
{
    public class GetReviewsByProductQueryHandler
    : IRequestHandler<GetReviewsByProductQuery, IEnumerable<ReviewResponseDto>>
    {
        private readonly IReviewRepository _repo;

        public GetReviewsByProductQueryHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ReviewResponseDto>> Handle(GetReviewsByProductQuery request, CancellationToken cancellationToken)
        {
            var reviews = await _repo.GetByProductIdAsync(request.ProductId);

            return reviews.Select(r => new ReviewResponseDto
            {
                ReviewId = r.ReviewId,
                Comment = r.Comment,
                Rating = r.Rating,
                ReviewDate = r.ReviewDate,
                UserName = r.User?.UserName,
                ProductName = r.Product?.Name,
                StoreName = r.Store?.Name
            });
        }
    }

}
