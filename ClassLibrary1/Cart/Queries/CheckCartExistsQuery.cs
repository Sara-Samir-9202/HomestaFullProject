using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class CheckCartExistsQuery : IRequest<bool>
    {
        public string UserId { get; set; } = null!;

        public CheckCartExistsQuery()
        {
        }

        public CheckCartExistsQuery(string userId)
        {
            UserId = userId;
        }
    }
}
