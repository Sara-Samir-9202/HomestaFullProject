using AutoMapper;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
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

        public UpdateSubCategoryCommandHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }

        public async Task<SubCategoryResponseDto> Handle(
            UpdateSubCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var subCategoryEntity =
                await _subCategoryRepository.GetByIdAsync(request.Dto.SubCategoryId);

            if (subCategoryEntity == null)
            {
                return null!;
            }

            _mapper.Map(request.Dto, subCategoryEntity);

            _subCategoryRepository.Update(subCategoryEntity);
            await _subCategoryRepository.SaveAsync();

            return _mapper.Map<SubCategoryResponseDto>(subCategoryEntity);
        }
    }
}
