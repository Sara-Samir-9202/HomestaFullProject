using MediatR;
using HomeFinish.Application.Review.DTOs;
namespace HomeFinish.Application.Review.Queries
{
    public class GetAllReviewsQuery : IRequest<IEnumerable<ReviewResponseDto>>
    {
    }

}
