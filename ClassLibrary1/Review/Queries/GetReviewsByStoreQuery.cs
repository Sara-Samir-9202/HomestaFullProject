using MediatR;
using HomeFinish.Application.Review.DTOs;

namespace HomeFinish.Application.Review.Queries
{
    public class GetReviewsByStoreQuery : IRequest<IEnumerable<ReviewResponseDto>>
    {
        public int StoreId { get; set; }
    }

}
