using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Dtos
{
    public class CategoryCreateDto
    {
        public string Name { get; set; }
        /*public IFormFile Image { get; set; }*/
       public byte[]? ImageBytes { get; set; }
        public string? ImageExtension { get; set; }
       

    }
}
