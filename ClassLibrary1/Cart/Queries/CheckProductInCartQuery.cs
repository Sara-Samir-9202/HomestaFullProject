using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class CheckProductInCartQuery : IRequest<ProductInCartDto>
    {
        public string UserId { get; set; } = null!;
        public int ProductId { get; set; }

        public CheckProductInCartQuery()
        {
        }

        public CheckProductInCartQuery(string userId, int productId)
        {
            UserId = userId;
            ProductId = productId;
        }
    }

    public class ProductInCartDto
    {
        public bool IsInCart { get; set; }
        public int? CartItemId { get; set; }
        public int? CurrentQuantity { get; set; }
    }
}