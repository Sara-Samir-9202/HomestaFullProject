using MediatR;
using HomeFinish.Application.Review.DTOs;


namespace HomeFinish.Application.Review.Queries
{
    public class GetReviewsByUserQuery : IRequest<IEnumerable<ReviewResponseDto>>
    {
        public string UserId { get; set; } = null!;
    }

}
