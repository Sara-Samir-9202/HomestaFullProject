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
        public string Name { get; set; }
        public string ImageUrl { get; set; }

    }
}
