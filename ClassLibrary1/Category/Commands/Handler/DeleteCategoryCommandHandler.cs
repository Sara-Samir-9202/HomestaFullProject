using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using HomeFinish.Domain.Entities;

using AutoMapper;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Commands.Handler
{
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, List<CategoryDto>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await _categoryRepository.GetByIdAsync(request.CategoryId);

            if (entity == null)
                throw new KeyNotFoundException($"Category with ID {request.CategoryId} not found.");

            _categoryRepository.Delete(entity);
            await _categoryRepository.SaveAsync();

            var categories = await _categoryRepository.GetAllAsync();

            return _mapper.Map<List<CategoryDto>>(categories);
        }
    }
}
