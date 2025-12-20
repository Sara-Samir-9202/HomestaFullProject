using AutoMapper;
using HomeFinish.Application.Category.Dtos;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Queries.Handler
{
    public class GetCategoryBySubCategoryIdQueryHandler
        : IRequestHandler<GetCategoryBySubCategoryIdQuery, CategoryDto>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public GetCategoryBySubCategoryIdQueryHandler(
            ICategoryRepository categoryRepository,
            IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<CategoryDto> Handle(
            GetCategoryBySubCategoryIdQuery request,
            CancellationToken cancellationToken)
        {
            var category =
                await _categoryRepository.GetCategoryBySubCategoryIdAsync(request.SubCategoryId);

            return _mapper.Map<CategoryDto>(category);
        }
    }
}
