using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries
{
    public class GetSubCategoryByCategoryIdQuery:IRequest<List<SubCategoryResponseDto>>
    {
        public int CategoryId { get; set; }
        public GetSubCategoryByCategoryIdQuery(int categoryId)
        {
            CategoryId = categoryId;
        }
    }
}
