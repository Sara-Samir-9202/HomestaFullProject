using AutoMapper;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries.Handler
{
    public class GetSubCategoryByCategoryIdQueryHandler: IRequestHandler<GetSubCategorybyCategoryIdQuery, List<SubCategoryResponseDto>>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public GetSubCategoryByCategoryIdQueryHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }

        public async Task<List<SubCategoryResponseDto>> Handle(
            GetSubCategorybyCategoryIdQuery request,
            CancellationToken cancellationToken)
        {
            var subCategories =
                await _subCategoryRepository.GetSubCategoryByCategoryIdAsync(request.CategoryId);

            return _mapper.Map<List<SubCategoryResponseDto>>(subCategories);
        }
    }
}
