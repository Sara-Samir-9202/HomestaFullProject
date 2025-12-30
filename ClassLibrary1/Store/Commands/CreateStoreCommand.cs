using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Commands
{
    public class CreateStoreCommand : IRequest<StoreDto>
    {
        public CreateStoreDto Dto { get; }
        public string SellerId { get; }

        public CreateStoreCommand(CreateStoreDto dto, string sellerId)
        {
            Dto = dto;
            SellerId = sellerId;
        }
    }
}
