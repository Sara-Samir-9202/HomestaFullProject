using AutoMapper;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Commands.Handler
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            
            var categoryEntity = await _categoryRepository.GetByIdAsync(request.Dto.CategoryId);

            if (categoryEntity == null)
            {
                return null!;
            }

          
            _mapper.Map(request.Dto, categoryEntity);

          
            _categoryRepository.Update(categoryEntity);
            await _categoryRepository.SaveAsync();

            return _mapper.Map<CategoryDto>(categoryEntity);
        }
    }
}
