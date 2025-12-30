using HomeFinish.Application.Cart.Commands;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class ClearCartCommandHandler : IRequestHandler<ClearCartCommand, bool>
    {
        private readonly ICartRepository _cartRepository;

        public ClearCartCommandHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            try
            {
                await _cartRepository.ClearCartAsync(request.UserId);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
