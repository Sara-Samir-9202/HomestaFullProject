using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Dtos
{
    public class SubCategoryCreateFormDto
    {
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public IFormFile? Image { get; set; }
        public decimal Price { get; set; }
    }
}
    
