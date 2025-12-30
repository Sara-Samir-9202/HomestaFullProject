using MediatR;

namespace HomeFinish.Application.Store.Commands
{
    public class DeleteStoreCommand : IRequest<bool>
    {
        private int id;

        public int StoreId { get; set; }
        public string? SellerId { get; set; }

        public DeleteStoreCommand(int storeId, string sellerId)
        {
            StoreId = storeId;
            SellerId = sellerId;
        }

        public DeleteStoreCommand(int id)
        {
            this.id = id;
        }
    }
}