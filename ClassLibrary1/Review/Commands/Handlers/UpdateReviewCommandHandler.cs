using MediatR;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Application.Review.Commands.Handlers
{
    public class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand, bool>
    {
        private readonly IReviewRepository _repo;

        public UpdateReviewCommandHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
        {
            var review = await _repo.GetByIdAsync(request.ReviewId);
            if (review == null)
                return false;

            review.Comment = request.Dto.Comment;
            review.Rating = request.Dto.Rating;

            _repo.Update(review);
            await _repo.SaveAsync();

            return true;
        }
    }

}
