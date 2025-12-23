using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Domain.Entities
{
    public class ResetPasswordCode
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Code { get; set; }   // 6 digits
        public string Token { get; set; }  // Identity Token
        public DateTime ExpiryDate { get; set; }
        public bool IsUsed { get; set; }
    }
}
