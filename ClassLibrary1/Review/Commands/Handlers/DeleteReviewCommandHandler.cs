using MediatR;
using HomeFinish.Domain.Shared.Repositories;

namespace HomeFinish.Application.Review.Commands.Handlers
{
    public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, bool>
    {
        private readonly IReviewRepository _repo;

        public DeleteReviewCommandHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
        {
            var review = await _repo.GetByIdAsync(request.ReviewId);
            if (review == null)
                return false;

            _repo.Delete(review);
            await _repo.SaveAsync();

            return true;
        }
    }

}
