using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartTotalQuery : IRequest<decimal>
    {
        public string UserId { get; set; } = null!;

        public GetCartTotalQuery()
        {
        }

        public GetCartTotalQuery(string userId)
        {
            UserId = userId;
        }
    }
}
