using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Queries
{
    public class GetSubCategoryByProductIdQuery:IRequest<List<SubCategoryResponseDto>>
    {
        public int ProductId { get; set; }
        public GetSubCategoryByProductIdQuery(int productId)
        {
            ProductId = productId;
        }
    }
}
