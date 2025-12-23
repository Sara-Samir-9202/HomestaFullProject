using AutoMapper;
using HomeFinish.Application.SubCategory.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries.Handler
{
    public class GetSubCategoryByProductIdQueryHandler : IRequestHandler<GetSubCategoryByProductIdQuery, List<SubCategoryResponseDto>>
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IMapper _mapper;

        public GetSubCategoryByProductIdQueryHandler(
            ISubCategoryRepository subCategoryRepository,
            IMapper mapper)
        {
            _subCategoryRepository = subCategoryRepository;
            _mapper = mapper;
        }
        public async Task<List<SubCategoryResponseDto>> Handle(
            GetSubCategoryByProductIdQuery request,
            CancellationToken cancellationToken)
        {
            var subCategories =
                await _subCategoryRepository.GetSubCategoryByProductIdAsync(request.ProductId);
            return _mapper.Map<List<SubCategoryResponseDto>>(subCategories);
        }


    }
}
