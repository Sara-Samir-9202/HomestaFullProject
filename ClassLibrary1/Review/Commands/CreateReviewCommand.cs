using MediatR;
using HomeFinish.Application.Review.DTOs;


namespace HomeFinish.Application.Review.Commands
{
    public class CreateReviewCommand : IRequest<int>
    {
        public ReviewCreateDto Dto { get; set; }
    }

}
