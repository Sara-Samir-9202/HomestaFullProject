using HomeFinish.Application.Category.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Queries
{
    public class SearchCategoryQuery : IRequest<List<CategoryDto>>
    {


        public string Keyword { get; set; }
        public SearchCategoryQuery(string keyword)
        {
            Keyword = keyword;
        }

    }
}

