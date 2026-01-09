namespace HomeFinish.Application.Order.DTOs
{
    public class OrderPriceValidator
    {
        public static bool ValidateOrderPrices(HomeFinish.Domain.Entities.Order order)
        {
            // Calculate expected total
            decimal expectedTotal = order.OrderItems.Sum(oi => oi.FinalPrice * oi.Quantity);

            // Check if stored total matches calculated total
            bool totalMatches = Math.Abs(order.TotalPrice - expectedTotal) < 0.01m;

            // Check each item's price calculation
            bool allItemsValid = order.OrderItems.All(oi =>
            {
                decimal expectedFinalPrice = oi.OriginalPrice * (100 - oi.DiscountPercentage) / 100;
                return Math.Abs(oi.FinalPrice - expectedFinalPrice) < 0.01m;
            });

            return totalMatches && allItemsValid;
        }

        public static void FixOrderPrices(HomeFinish.Domain.Entities.Order order)
        {
            // Recalculate final prices for each item
            foreach (var item in order.OrderItems)
            {
                item.FinalPrice = item.OriginalPrice * (100 - item.DiscountPercentage) / 100;
            }

            // Recalculate order total
            order.TotalPrice = order.OrderItems.Sum(oi => oi.FinalPrice * oi.Quantity);
        }
    }
}
