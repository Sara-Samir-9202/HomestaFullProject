using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeFinish.Application.SubCategory.Dtos; // ضروري لو SubCategoryResponseDto هنا

namespace HomeFinish.Application.SubCategory.Queries
{
    public class GetSubCategoryByIdQuery : IRequest<SubCategoryResponseDto>
    {
        public int SubCategoryId { get; set; }

        public GetSubCategoryByIdQuery(int subCategoryId)
        {
            SubCategoryId = subCategoryId;
        }
    }
}
