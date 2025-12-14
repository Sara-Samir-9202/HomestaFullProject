using AutoMapper;
using Azure.Core;
using HomeFinish.Application.Category.Commands;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HomeFinish.Application.Category.Commands.Handler
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var categoryEntity = _mapper.Map<Domain.Entities.Category>(request.Dto);

            
            await _categoryRepository.AddAsync(categoryEntity);
            await _categoryRepository.SaveAsync();

            return _mapper.Map<CategoryDto>(categoryEntity);
        }
    }
}

