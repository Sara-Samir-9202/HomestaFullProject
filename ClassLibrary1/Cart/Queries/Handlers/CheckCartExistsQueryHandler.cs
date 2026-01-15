using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeFinish.Application.Cart.Queries.Handlers
{
    public class CheckCartExistsQueryHandler : IRequestHandler<CheckCartExistsQuery, bool>
    {
        private readonly ICartRepository _cartRepository;

        public CheckCartExistsQueryHandler(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public async Task<bool> Handle(CheckCartExistsQuery request, CancellationToken cancellationToken)
        {
            return await _cartRepository.CartExistsAsync(request.UserId);
        }
    }

}
