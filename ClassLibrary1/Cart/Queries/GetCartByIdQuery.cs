using HomeFinish.Application.Cart.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartByIdQuery : IRequest<CartDto?>
    {
        public int CartId { get; set; }
        public string UserId { get; set; } = null!;

        //public GetCartByIdQuery()
        //{
        //}

        public GetCartByIdQuery(int cartId, string userId)
        {
            CartId = cartId;
            UserId = userId;
        }
    }
}
