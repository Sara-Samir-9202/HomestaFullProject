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
    public class UpdateCategoryCommandHandler
        : IRequestHandler<UpdateCategoryCommand, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorage;

        public UpdateCategoryCommandHandler(
            ICategoryRepository categoryRepository,
            IMapper mapper,
            IFileStorageService fileStorage)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _fileStorage = fileStorage;
        }

        public async Task<CategoryDto> Handle(
            UpdateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            // 1️⃣ جلب الـ Category الحالي من الداتابيز
            var categoryEntity = await _categoryRepository.GetByIdAsync(request.Dto.Id);
            if (categoryEntity == null)
                throw new Exception("Category not found");

            // 2️⃣ تحديث الحقول
            categoryEntity.Name = request.Dto.Name;
            

            // 3️⃣ تحديث الصورة لو موجودة
            if (request.Dto.ImageBytes != null && request.Dto.ImageExtension != null)
            {
                categoryEntity.ImagePath = await _fileStorage.SaveFileAsync(
                    request.Dto.ImageBytes,
                    request.Dto.ImageExtension
                );
            }

            // 4️⃣ حفظ التغييرات
            _categoryRepository.Update(categoryEntity);
            await _categoryRepository.SaveAsync();

            // 5️⃣ إعادة الـ DTO للـ Controller
            return _mapper.Map<CategoryDto>(categoryEntity);
        }
    }
}
