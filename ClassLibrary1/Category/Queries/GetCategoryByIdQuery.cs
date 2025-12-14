using HomeFinish.Application.Category.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Queries
{
    public class GetCategoryByIdQuery : IRequest<CategoryDto>
    {
        public int Id { get; set; }  
        public GetCategoryByIdQuery(int id)
        {
            Id = id;  
        }
    }
}
