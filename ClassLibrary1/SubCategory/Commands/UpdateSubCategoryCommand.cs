using HomeFinish.Application.SubCategory.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Commands
{
    public class UpdateSubCategoryCommand: IRequest<SubCategoryResponseDto>
    {
        public int Id { get; set; } 
        public SubCategoryUpdateDto Dto { get; set; }

    }
}
