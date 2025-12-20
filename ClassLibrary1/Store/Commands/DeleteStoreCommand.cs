using MediatR;

namespace HomeFinish.Application.Store.Commands
{
    public class DeleteStoreCommand : IRequest<bool>
    {
        public int StoreId { get; set; }

        public DeleteStoreCommand(int storeId)
        {
            StoreId = storeId;
        }
    }
}