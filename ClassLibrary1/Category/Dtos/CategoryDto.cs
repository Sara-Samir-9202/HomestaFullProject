using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Dtos
{
    public class CategoryDto
    {

        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string? ImagePath { get; set; }
        /*public byte[]? ImageBytes { get; set; }
        public string? ImageExtension { get; set; }
        */
    }
}


