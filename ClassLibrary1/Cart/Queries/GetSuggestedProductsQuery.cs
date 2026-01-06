using HomeFinish.Application.Cart.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetSuggestedProductsQuery : IRequest<List<SuggestedProductDto>>
    {
        public string UserId { get; set; } = null!;
        public int Count { get; set; } = 6;

        public GetSuggestedProductsQuery()
        {
        }

        public GetSuggestedProductsQuery(string userId, int count = 6)
        {
            UserId = userId;
            Count = count;
        }
    }
}
