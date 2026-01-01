using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Auth.DTOs
{
    public class ResendResetCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }
}
