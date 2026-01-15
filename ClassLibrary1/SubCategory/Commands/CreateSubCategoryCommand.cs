using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HomeFinish.Application.SubCategory.Dtos;

namespace HomeFinish.Application.SubCategory.Commands
{
    public class CreateSubCategoryCommand:IRequest<SubCategoryResponseDto>
    {
        public SubCategoryCreateDto Dto { get; set; }
        
    }
}
