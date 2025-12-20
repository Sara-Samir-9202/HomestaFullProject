using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Dtos.Package
{
    public class PackageDto
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int ItemsCount { get; set; }
    }
}
