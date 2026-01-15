using MediatR;

namespace HomeFinish.Application.Review.Commands
{
    public class DeleteReviewCommand : IRequest<bool>
    {
        public int ReviewId { get; set; }
    }

}
