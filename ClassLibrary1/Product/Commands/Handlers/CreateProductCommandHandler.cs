using AutoMapper;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class CreateProductCommandHandler :
        IRequestHandler<CreateProductCommand, ProductDTO>

    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            IMapper mapper
            )
        {
            _mapper = mapper;
            _productRepository = productRepository;
        }
        async Task<ProductDTO> IRequestHandler<CreateProductCommand, ProductDTO>.Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var productMapper = _mapper.Map<Domain.Entities.Product>(request.Product);
                await _productRepository.AddAsync(productMapper);
                await _productRepository.SaveAsync();
                foreach (var color in request.Product.Colors.Distinct())
                {
                    productMapper.Colors.Add(new ColorProduct
                    {
                        Color = color,
                        ProductId = productMapper.ProductId
                    });
                }
                await _productRepository.SaveAsync();
                return _mapper.Map<ProductDTO>(productMapper);
            }
            catch (Exception e)
            {
                throw new ApplicationException("Failed: " + e.Message, e);
            }
        }
    }
}
