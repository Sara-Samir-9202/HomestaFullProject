using MediatR;
using HomeFinish.Application.Review.DTOs;

namespace HomeFinish.Application.Review.Queries
{
    public class GetReviewsByProductQuery : IRequest<IEnumerable<ReviewResponseDto>>
    {
        public int ProductId { get; set; }
    }

}
