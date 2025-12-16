using AutoMapper;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, string>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public DeleteProductCommandHandler(
            IProductRepository productRepository,
            IMapper mapper
            )
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }
        public async Task<string> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(request.ProductId);
                if (product == null) return "product Not Found";
                _productRepository.Delete(product);
                await _productRepository.SaveAsync();
                return "Success";
            }
            catch (Exception e)
            {
                return "Failed :" + e.Message;
            }
        }
    }
}
