using HomeFinish.Application.Category.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Commands
{
    public class UpdateCategoryCommand : IRequest<CategoryDto>
    {
        public CategoryUpdateDto Dto { get; set; }

        public UpdateCategoryCommand()
        {
        }
    }

}

