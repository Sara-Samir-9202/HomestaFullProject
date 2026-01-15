using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Queries.Handlers
{
    public class OrderDetailsHandler : IRequestHandler<GetOrderDetailsQuery, OrderDetailsResponseDto>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper _mapper;
        public OrderDetailsHandler(IOrderRepo orderRepo, IMapper mapper)
        {
            this._orderRepo = orderRepo;
            this._mapper = mapper;
        }
        public async Task<OrderDetailsResponseDto> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
        {
            var isAdminOrSeller = request.UserRoles.Any(r => r == "Admin" || r == "Seller");
            var orderDetails = await _orderRepo.GetOrderDetailsAsync(request.OrderId, request.UserId,isAdminOrSeller);
            if (orderDetails == null)
                return null; 
            var result = _mapper.Map<OrderDetailsResponseDto>(orderDetails);
            if (result.OrderTotal != result.DatabaseTotal)
            {
                // recalculate
                result.DatabaseTotal = result.OrderTotal;
            }
            return result;
        }
    }


}
