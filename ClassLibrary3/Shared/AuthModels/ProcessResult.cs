using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Domain.Shared.AuthModels
{
    public class ProcessResult
    {
        public bool IsSucceeded { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
