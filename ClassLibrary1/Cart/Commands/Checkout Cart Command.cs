using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Commands
{
    public class CheckoutCartCommand : IRequest<bool>
    {
        public string UserId { get; set; } = null!;
        public int CartId { get; set; }
    }
}
