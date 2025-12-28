using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Dtos
{
    public class CategoryUpdateFormDto
    {
        public string Name { get; set; }
        

        public IFormFile? Image { get; set; }
    }
}
