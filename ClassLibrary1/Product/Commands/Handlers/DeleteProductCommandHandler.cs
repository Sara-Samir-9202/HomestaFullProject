using AutoMapper;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public DeleteProductCommandHandler(
            IProductRepository productRepository,
            IMapper mapper
            )
        {

            _productRepository = productRepository;
        }
        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(request.productId);
                if (product == null) return false;
                _productRepository.Delete(product);
                await _productRepository.SaveAsync();
                return true;
            }
            catch (Exception e)
            {
                throw new Exception("Failed :" + e.Message);
            }
        }
    }
}
