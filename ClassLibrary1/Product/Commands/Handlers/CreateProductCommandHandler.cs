using AutoMapper;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Infrastructure.Repositories;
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
                //var product = new Domain.Entities.Product()
                //{
                //    Description = request.productDTO.Description,
                //    Name = request.productDTO.Name,
                //    SubCategoryId = request.productDTO.SubCategoryId,
                //};
                await _productRepository.AddAsync(productMapper);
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
