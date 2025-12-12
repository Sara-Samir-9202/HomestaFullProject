using MediatR;
using HomeFinish.Application.Review.DTOs;

namespace HomeFinish.Application.Review.Commands
{
    public class UpdateReviewCommand : IRequest<bool>
    {
        public int ReviewId { get; set; }
        public ReviewUpdateDto Dto { get; set; }
    }

}
