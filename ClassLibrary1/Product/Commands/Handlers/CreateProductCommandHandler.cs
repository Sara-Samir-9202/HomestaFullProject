using AutoMapper;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;


namespace HomeFinish.Application.Product.Commands.Handlers
{
    public class CreateProductCommandHandler :
        IRequestHandler<CreateProductCommand, string>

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
        public async Task<string> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var productMapper = _mapper.Map<Domain.Entities.Product>(request.productDTO);
                await _productRepository.AddAsync(productMapper);
                await _productRepository.SaveAsync();
                foreach (var color in request.productDTO.Colors.Distinct())
                {
                    productMapper.Colors.Add(new ColorProduct
                    {
                        Color = color,
                        ProductId = productMapper.ProductId
                    });
                }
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
