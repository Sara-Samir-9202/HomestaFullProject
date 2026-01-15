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
    public class UpdateSubCategoryCommandHandler
        : IRequestHandler<UpdateSubCategoryCommand, SubCategoryResponseDto>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;
        private readonly IFileStorageService _fileStorage;

        public UpdateSubCategoryCommandHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper,
            IFileStorageService fileStorage)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
            _fileStorage = fileStorage;
        }

        public async Task<SubCategoryResponseDto> Handle(
            UpdateSubCategoryCommand request,
            CancellationToken cancellationToken)
        {
            // 1️⃣ Fetch existing entity
            var existingSubCategory = await _subCategoryRepository.GetByIdAsync(request.Dto.Id);
            
            if (existingSubCategory == null)
            {
                throw new KeyNotFoundException($"SubCategory with ID {request.Dto.Id} not found or is deleted.");
            }

            // 2️⃣ Update properties (Name and Price only)
            existingSubCategory.Name = request.Dto.Name;
            existingSubCategory.Price = request.Dto.Price;

            // 3️⃣ Save image if provided
            if (request.Dto.ImageBytes != null && request.Dto.ImageExtension != null)
            {
                existingSubCategory.ImagePath = await _fileStorage.SaveFileAsync(
                    request.Dto.ImageBytes,
                    request.Dto.ImageExtension
                );
            }

            // 4️⃣ Save to Database
            _subCategoryRepository.Update(existingSubCategory);
            await _subCategoryRepository.SaveAsync();

            // 5️⃣ Return Response DTO
            return _mapper.Map<SubCategoryResponseDto>(existingSubCategory);
        }
    }
}
