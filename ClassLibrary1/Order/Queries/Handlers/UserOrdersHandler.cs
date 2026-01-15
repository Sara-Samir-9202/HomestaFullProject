using AutoMapper;
using HomeFinish.Application.Order.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;

namespace HomeFinish.Application.Order.Queries.Handlers
{
    public class UserOrdersHandler : IRequestHandler<GetUserOrdersQuery, List<UserOrdersResponseDto>>
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper _mapper;
        public UserOrdersHandler(IOrderRepo orderRepo, IMapper mapper)
        {
            this._orderRepo = orderRepo;
            this._mapper = mapper;
        }
        public async Task<List<UserOrdersResponseDto>> Handle(GetUserOrdersQuery request, CancellationToken cancellationToken)
        {
            var orderList = await _orderRepo.GetAllByUserIdAsync(request.UserId);
            var orderListMapper = _mapper.Map<List<UserOrdersResponseDto>>(orderList);
            return orderListMapper;
        }
    }

}
