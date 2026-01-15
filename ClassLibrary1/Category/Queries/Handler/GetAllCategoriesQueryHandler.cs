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
    public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
    {

        
            private readonly ICategoryRepository _categoryRepository;
            private readonly IMapper _mapper;

            public GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository, IMapper mapper)
            {
                _categoryRepository = categoryRepository;
                _mapper = mapper;


            }

            public async Task<List<CategoryDto>> Handle(
                GetAllCategoriesQuery request,
                CancellationToken cancellationToken)
            {
                var Categories = await _categoryRepository.GetAllAsync();
                return _mapper.Map<List<CategoryDto>>(Categories);


            }
        }
    }


