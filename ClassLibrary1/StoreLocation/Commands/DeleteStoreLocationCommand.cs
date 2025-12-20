using MediatR;

namespace HomeFinish.Application.StoreLocation.Commands
{
    public class DeleteStoreLocationCommand:IRequest<bool>
    {
        public int LocationId { get; }

        public DeleteStoreLocationCommand(int locationId)
        {
            LocationId = locationId;
        }
    }
}
