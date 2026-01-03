using AutoMapper;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Product.Queries.Handlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDTO>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public GetProductByIdQueryHandler(IProductRepository productRepository,
            IMapper mapper
            )
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<ProductDTO> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(request.Id);
                if (product == null) return null;
                var productMapper = _mapper.Map<ProductDTO>(product);
                return productMapper;
            }
            catch (Exception e)
            {
                return null;
            }


        }
    }
}
