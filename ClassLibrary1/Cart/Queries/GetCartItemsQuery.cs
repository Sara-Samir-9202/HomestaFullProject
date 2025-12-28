using HomeFinish.Application.Cart.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartItemsQuery : IRequest<List<CartItemDto>>
    {
        public string UserId { get; set; } = null!;

        public GetCartItemsQuery()
        {
        }

        public GetCartItemsQuery(string userId)
        {
            UserId = userId;
        }
    }
}
