using AutoMapper;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries.Handler
{
    public class GetAllSubCategoriesQueryHandler
        : IRequestHandler<GetAllSubCategoriesQuery, List<SubCategoryResponseDto>>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public GetAllSubCategoriesQueryHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }

        public async Task<List<SubCategoryResponseDto>> Handle(
            GetAllSubCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var subCategories =
                await _subCategoryRepository.GetAllAsync();

            return _mapper.Map<List<SubCategoryResponseDto>>(subCategories);
        }
    }
}
