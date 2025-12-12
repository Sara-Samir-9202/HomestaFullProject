using MediatR;
using HomeFinish.Application.Review.DTOs;

namespace HomeFinish.Application.Review.Queries
{
    public class GetReviewByIdQuery : IRequest<ReviewResponseDto?>
    {
        public int ReviewId { get; set; }
    }

}
