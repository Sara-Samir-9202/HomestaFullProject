using HomeFinish.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Category.Dtos
{
    public class CategoryUpdateDto
    {
      public int Id { get; set; }
        public string Name { get; set; }
        public byte[]? ImageBytes { get; set; }
        public string? ImageExtension { get; set; }
    }
}
