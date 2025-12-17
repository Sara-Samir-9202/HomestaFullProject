using AutoMapper;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, string>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(
            IProductRepository productRepository,
            IMapper mapper
            )
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }
        public async Task<string> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(request.productId);
                if (product == null) return "product Not Found";
                var productMapper = _mapper.Map(request.ProductDTO, product);
                _productRepository.Update(productMapper);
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
