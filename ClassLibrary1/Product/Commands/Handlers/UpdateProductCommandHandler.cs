using AutoMapper;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDTO>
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
        public async Task<ProductDTO> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository
                .GetAllWithColorsAsync()
                .ContinueWith(t => t.Result.FirstOrDefault(p => p.ProductId == request.productId));

            if (product == null)
                return null;

            // Update scalar properties
            _mapper.Map(request.Product, product);

            // 🔥 FIX COLORS
            product.Colors.Clear();

            foreach (var color in request.Product.Colors.Distinct())
            {
                product.Colors.Add(new ColorProduct
                {
                    Color = color,
                    ProductId = product.ProductId
                });
            }

            _productRepository.Update(product);
            await _productRepository.SaveAsync();

            return _mapper.Map<ProductDTO>(product);
        }

    }
}

