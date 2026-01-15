using AutoMapper;
using HomeFinish.Application.SubCategory.Commands;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using HomeFinish.Domain.Shared.Services;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Commands.Handler
{
    public class CreateSubCategoryCommandHandler
        : IRequestHandler<CreateSubCategoryCommand, SubCategoryResponseDto>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorage;

        public CreateSubCategoryCommandHandler(
            ISubCategoryRepository subCategoryRepository,
            ICategoryRepository categoryRepository,
            IMapper mapper,
            IFileStorageService fileStorage)
        {
            _subCategoryRepository = subCategoryRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _fileStorage = fileStorage;
        }

        public async Task<SubCategoryResponseDto> Handle(
            CreateSubCategoryCommand request,
            CancellationToken cancellationToken)
        {
            // 0️⃣ Validate Category
            var category = await _categoryRepository.GetByIdAsync(request.Dto.CategoryId);
            if (category == null)
            {
                 throw new KeyNotFoundException($"Category with ID {request.Dto.CategoryId} not found or is deleted.");
            }

            // 1️⃣ Map DTO → Entity
            var subCategoryEntity = _mapper.Map<HomeFinish.Domain.Entities.SubCategory>(request.Dto);

            // 2️⃣ حفظ الصورة لو موجودة
            if (request.Dto.ImageBytes != null && request.Dto.ImageExtension != null)
            {
                subCategoryEntity.ImagePath = await _fileStorage.SaveFileAsync(
                    request.Dto.ImageBytes,
                    request.Dto.ImageExtension
                );
            }

            // 3️⃣ Save في الداتابيز
            await _subCategoryRepository.AddAsync(subCategoryEntity);
            await _subCategoryRepository.SaveAsync();

            // 4️⃣ رجوع Response DTO
            return _mapper.Map<SubCategoryResponseDto>(subCategoryEntity);
        }
    }
}
