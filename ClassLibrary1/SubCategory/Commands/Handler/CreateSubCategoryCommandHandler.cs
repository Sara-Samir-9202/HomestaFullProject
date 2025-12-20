using AutoMapper;
using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;


namespace HomeFinish.Application.SubCategory.Commands.Handler
{
    public class CreateSubCategoryCommandHandler
        : IRequestHandler<CreateSubCategoryCommand,SubCategoryResponseDto>
    {
        private readonly ISubCategoryRepository _subcategoryRepository;
        private readonly IMapper _mapper;

        public CreateSubCategoryCommandHandler(
            ISubCategoryRepository subcategoryRepository, IMapper mapper)
        {
            _subcategoryRepository = subcategoryRepository;
            _mapper = mapper;
        }

        public async Task<SubCategoryResponseDto> Handle(
            CreateSubCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var subCategoryEntity =
                _mapper.Map<Domain.Entities.SubCategory>(request.Dto);

            await _subcategoryRepository.AddAsync(subCategoryEntity);
            await _subcategoryRepository.SaveAsync();

            return _mapper.Map<SubCategoryResponseDto>(subCategoryEntity);
        }
    }
}
