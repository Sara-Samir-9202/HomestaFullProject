using HomeFinish.Application.Category.Dtos;
using MediatR;

namespace HomeFinish.Application.Category.Queries
{
    public class GetCategoryBySubCategoryIdQuery : IRequest<CategoryDto>
    {
        public int SubCategoryId { get; set; }

        public GetCategoryBySubCategoryIdQuery(int subCategoryId)
        {
            this.SubCategoryId = subCategoryId;
        }
    }
}

