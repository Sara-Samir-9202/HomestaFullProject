using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace HomeFinish.Application.Category.Services
{
    public class CategoryService
    {
        private readonly IFileStorageService _fileStorage;
        public CategoryService(IFileStorageService fileStorage)
        {
            _fileStorage = fileStorage;
        }
        public async Task<HomeFinish.Domain.Entities.Category> CreateAsync(CategoryCreateDto dto)
        {
            var Category = new HomeFinish.Domain.Entities.Category
            {
                Name = dto.Name
            };

            if (dto.ImageBytes != null)
            {
                Category.ImagePath = await _fileStorage.SaveFileAsync(
                    dto.ImageBytes,
                    dto.ImageExtension!
                );
            }

            // save to database here (repo)
            return Category;

        }
    }
}
