using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Dtos
{
    public class SubCategoryResponseDto
    {

        public int SubCategoryId { get; set; }
        public string Name { get; set; }
        public string? ImagePath { get; set; }
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
     
        

    }
}
