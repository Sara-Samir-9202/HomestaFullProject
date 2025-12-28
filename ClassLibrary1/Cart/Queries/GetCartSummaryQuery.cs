using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries
{
    public class GetCartSummaryQuery : IRequest<CartSummaryDto>
    {
        public string UserId { get; set; } = null!;
        public string? CountryCode { get; set; } = "EG";

        public GetCartSummaryQuery()
        {
        }

        public GetCartSummaryQuery(string userId, string? countryCode = "EG")
        {
            UserId = userId;
            CountryCode = countryCode;
        }
    }
   public class CartSummaryDto
    {
        public decimal SubTotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal GrandTotal { get; set; }
        public int TotalItems { get; set; }
        public bool FreeShipping { get; set; }
        public string Currency { get; set; } = "EGP";
    }
}
