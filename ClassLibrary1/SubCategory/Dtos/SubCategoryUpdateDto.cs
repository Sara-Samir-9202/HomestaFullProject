using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.SubCategory.Dtos
{
    public class SubCategoryUpdateDto
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }  
        public byte[]? ImageBytes { get; set; }
        public string? ImageExtension { get; set; }

    }
}


