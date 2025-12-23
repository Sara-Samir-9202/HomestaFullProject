using HomeFinish.Domain.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Infrastructure.Services
{
    public class NumericCodeGenerator : IGenerateCode
    {
        public string GenerateRandomCode()
        {
            return new Random().Next(100000,999999).ToString();
        }
    }
}
