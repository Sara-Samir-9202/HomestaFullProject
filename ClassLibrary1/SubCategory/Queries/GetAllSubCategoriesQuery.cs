using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries
{
    public class GetAllSubCategoriesQuery:IRequest<List<SubCategoryResponseDto>>
    {
        public SubCategoryResponseDto Dto { get; set; }
    }
}
