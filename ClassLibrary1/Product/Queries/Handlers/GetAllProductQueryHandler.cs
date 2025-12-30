using AutoMapper;
using HomeFinish.Application.Product.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Product.Queries.Handlers
{
    public class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, List<ProductDTO>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        public GetAllProductQueryHandler(IProductRepository productRepository,
            IMapper mapper
            )
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }
        public async Task<List<ProductDTO>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var productsList = await _productRepository.GetAllWithColorsAsync();
                var productsListMapper = _mapper.Map<List<ProductDTO>>(productsList);
                return productsListMapper;
            }
            catch (Exception e)
            {
                return null;
            }
           
        }
    }
}
