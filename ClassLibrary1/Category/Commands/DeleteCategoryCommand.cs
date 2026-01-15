using HomeFinish.Application.Category.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Commands
{
    public class DeleteCategoryCommand :IRequest<List<CategoryDto>>
    {
        
            public int CategoryId { get; set; }
        public DeleteCategoryCommand(int categoryId)
        {
            CategoryId = categoryId;
        }



    }
}
