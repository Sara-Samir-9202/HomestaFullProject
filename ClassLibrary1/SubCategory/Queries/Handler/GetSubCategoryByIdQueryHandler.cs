using AutoMapper;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries.Handler
{
    public class GetSubCategoryByIdQueryHandler
        : IRequestHandler<GetSubCategoryByIdQuery, SubCategoryResponseDto>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public GetSubCategoryByIdQueryHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }

        public async Task<SubCategoryResponseDto> Handle(
            GetSubCategoryByIdQuery request,
            CancellationToken cancellationToken)
        {
            var subCategory =
                await _subCategoryRepository.GetByIdAsync(request.SubCategoryId);

            return _mapper.Map<SubCategoryResponseDto>(subCategory);
        }
    }
}
