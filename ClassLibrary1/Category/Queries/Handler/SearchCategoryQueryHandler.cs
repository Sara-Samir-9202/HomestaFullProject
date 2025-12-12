using AutoMapper;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Queries.Handler
{
    public class SearchCategoryQueryHandler : IRequestHandler<SearchCategoryQuery, List<CategoryDto>>
    {

        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public SearchCategoryQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> Handle(SearchCategoryQuery request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.SearchAsync(request.Keyword);
            return _mapper.Map<List<CategoryDto>>(categories);
        }
    }
}

  
