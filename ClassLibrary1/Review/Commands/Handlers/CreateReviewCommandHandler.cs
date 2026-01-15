using MediatR;
using HomeFinish.Domain.Shared.Repositories;


namespace HomeFinish.Application.Review.Commands.Handlers
{
    public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, int>
    {
        private readonly IReviewRepository _repo;

        public CreateReviewCommandHandler(IReviewRepository repo)
        {
            _repo = repo;
        }

        public async Task<int> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
        {
            var entity = new HomeFinish.Domain.Entities.Review 
            {
                Comment = request.Dto.Comment,
                Rating = request.Dto.Rating,
                ReviewDate = DateTime.Now,
                UserId = request.Dto.UserId,
                ProductId = request.Dto.ProductId,
                StoreId = request.Dto.StoreId
            };

            await _repo.AddAsync(entity);
            await _repo.SaveAsync();

            return entity.ReviewId;
        }
    }

}
