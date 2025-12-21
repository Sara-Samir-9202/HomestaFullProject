using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Dtos.Package
{
    public class CreatePackageItemDto
    {

        public string Description { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }
    }
}
