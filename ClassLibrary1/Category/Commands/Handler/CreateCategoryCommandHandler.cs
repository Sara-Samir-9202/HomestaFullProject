using AutoMapper;
using HomeFinish.Application.Category.Commands;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Shared.Services;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Commands.Handler
{
    public class CreateCategoryCommandHandler
        : IRequestHandler<CreateCategoryCommand, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorage;

        public CreateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IMapper mapper,
            IFileStorageService fileStorage)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _fileStorage = fileStorage;
        }

        public async Task<CategoryDto> Handle(
    CreateCategoryCommand request,
    CancellationToken cancellationToken)
        {
            var categoryEntity = _mapper.Map<HomeFinish.Domain.Entities.Category>(request.Dto);

            if (request.Dto.ImageBytes != null && request.Dto.ImageExtension != null)
            {
                // حفظ الصورة على السيرفر
                categoryEntity.ImagePath = await _fileStorage.SaveFileAsync(
                    request.Dto.ImageBytes,
                    request.Dto.ImageExtension
                );
            }

            await _categoryRepository.AddAsync(categoryEntity);
            await _categoryRepository.SaveAsync();

            return _mapper.Map<CategoryDto>(categoryEntity);
        }

    }
}
