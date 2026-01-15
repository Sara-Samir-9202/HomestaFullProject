using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HomeFinish.Application.Store.Handlers
{
    public class CreateStoreCommandHandler : IRequestHandler<CreateStoreCommand, StoreDto>
    {
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<HomeFinish.Domain.Entities.User> _userManager;

        public CreateStoreCommandHandler(
            IStoreRepository storeRepository,
            UserManager<HomeFinish.Domain.Entities.User> userManager)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
        }

        public async Task<StoreDto> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.SellerId);
            if (user == null)
                throw new Exception("User not found");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("Seller"))
                throw new Exception("User must be Seller");

            var store = new HomeFinish.Domain.Entities.Store
            {
                Name = request.Dto.Name,
                Phone = request.Dto.Phone,
                Email = request.Dto.Email,
                Address = request.Dto.Address,
                WorkingHours = request.Dto.WorkingHours,
                HasWhatsapp = request.Dto.HasWhatsapp,
                HasSms = request.Dto.HasSms,
                SellerId = request.SellerId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _storeRepository.AddAsync(store);
            await _storeRepository.SaveAsync();

            return new StoreDto
            {
                StoreId = store.StoreId,
                Name = store.Name,
                Phone = store.Phone,
                Email = store.Email,
                Address = store.Address,
                WorkingHours = store.WorkingHours,
                HasWhatsapp = store.HasWhatsapp,
                HasSms = store.HasSms,
                SellerId = store.SellerId,
                SellerName = user.UserName!
            };
        }
    }
}
