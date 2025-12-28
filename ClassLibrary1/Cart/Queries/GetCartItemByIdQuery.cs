using HomeFinish.Application.Cart.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartItemByIdQuery : IRequest<CartItemDto?>
    {
        public int CartItemId { get; set; }
        public string UserId { get; set; } = null!;

        public GetCartItemByIdQuery()
        {
        }

        public GetCartItemByIdQuery(int cartItemId, string userId)
        {
            CartItemId = cartItemId;
            UserId = userId;
        }
    }
}
