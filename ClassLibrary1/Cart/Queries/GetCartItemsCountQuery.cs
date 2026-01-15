using HomeFinish.Application.Cart.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartItemsCountQuery : IRequest<CartCountDto>
    {
        public string UserId { get; set; } = null!;

        public GetCartItemsCountQuery()
        {
        }

        public GetCartItemsCountQuery(string userId)
        {
            UserId = userId;
        }
    }
}