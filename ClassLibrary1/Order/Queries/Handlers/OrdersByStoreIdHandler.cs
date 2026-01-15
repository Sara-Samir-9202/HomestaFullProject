using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Queries.Handlers
{
    public class OrdersByStoreIdHandler
    : IRequestHandler<GetOrdersByStoreIdQuery, List<OrderResponseDto>>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper _mapper;

        public OrdersByStoreIdHandler(IOrderRepo orderRepo, IMapper mapper)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
        }

        public async Task<List<OrderResponseDto>> Handle(
            GetOrdersByStoreIdQuery request,
            CancellationToken cancellationToken)
        {
            var orders = await _orderRepo.GetOrdersByStoreIdAsync(request.StoreId);

            var mappedOrders = _mapper.Map<List<OrderResponseDto>>(orders);
            foreach (var order in mappedOrders)
            {
                order.Items = order.Items
                    .Where(i => i.StoreId == request.StoreId)
                    .ToList();
                order.TotalPrice = order.Items.Sum(i => i.Total);
            }

            return mappedOrders.Where(o => o.Items.Any()).ToList();

        }
    }

}
