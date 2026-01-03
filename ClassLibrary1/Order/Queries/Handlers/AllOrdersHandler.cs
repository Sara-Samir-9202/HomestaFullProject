using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Queries.Handlers
{
    public class AllOrdersHandler
    : IRequestHandler<GetAllOrdersQuery, List<OrderResponseDto>>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper _mapper;

        public AllOrdersHandler(IOrderRepo orderRepo,IMapper mapper)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
        }

        public async Task<List<OrderResponseDto>> Handle(
            GetAllOrdersQuery request,
            CancellationToken cancellationToken)
        {
            var orders = await _orderRepo.GetAllOrdersAsync();

            return _mapper.Map<List<OrderResponseDto>>(orders);
        }
    }

}
