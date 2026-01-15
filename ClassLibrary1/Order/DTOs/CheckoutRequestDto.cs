using HomeFinish.Domain.Entities;

namespace HomeFinish.Application.Order.DTOs
{
    public class CheckoutRequestDto
    {
        public int OrderId { get; set; }
        public paymentMethod PaymentMethod { get; set; }
    }

}
