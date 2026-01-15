using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using AutoMapper;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Commands.Handler
{
    public class DeleteSubCategoryCommandHandler : IRequestHandler<DeleteSubCategoryCommand, List<SubCategoryResponseDto>>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public DeleteSubCategoryCommandHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }

        public async Task<List<SubCategoryResponseDto>> Handle(
            DeleteSubCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var entity = await _subCategoryRepository
                .GetByIdAsync(request.SubCategoryId);

            if (entity == null)
                throw new KeyNotFoundException(
                    $"SubCategory with ID {request.SubCategoryId} not found.");

            _subCategoryRepository.Delete(entity);
            await _subCategoryRepository.SaveAsync();

            var subCategories = await _subCategoryRepository.GetAllAsync();

            return _mapper.Map<List<SubCategoryResponseDto>>(subCategories);
        }
    }
}
