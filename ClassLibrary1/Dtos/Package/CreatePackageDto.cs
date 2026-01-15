using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Dtos.Package
{
    public class CreatePackageDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<CreatePackageItemDto> Items { get; set; }
    }
}
