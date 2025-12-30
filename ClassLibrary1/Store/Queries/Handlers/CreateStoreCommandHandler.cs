using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HomeFinish.Application.Store.Handlers
{
    public class CreateStoreCommandHandler : IRequestHandler<CreateStoreCommand, StoreDto>
    {
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<HomeFinish.Domain.Entities.User> _userManager;

        public CreateStoreCommandHandler(IStoreRepository storeRepository, UserManager<HomeFinish.Domain.Entities.User> userManager)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
        }

        public async Task<StoreDto> Handle(CreateStoreCommand request, CancellationToken cancellationToken)
        {
            // التحقق من أن المستخدم موجود وهو Seller
            var user = await _userManager.FindByIdAsync(request.SellerId);
            if (user == null)
                throw new Exception("المستخدم غير موجود");

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("Seller"))
                throw new Exception("المستخدم يجب أن يكون Seller");

            var store = new HomeFinish.Domain.Entities.Store
            {
                Name = request.Name,
                Phone = request.Phone,
                Email = request.Email,
                Address = request.Address,
                WorkingHours = request.WorkingHours,
                HasWhatsapp = request.HasWhatsapp,
                HasSms = request.HasSms,
                SellerId = request.SellerId,
                IsActive = true,
                CreatedAt = DateTime.Now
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
                SellerName = user.UserName
            };
        }
    }
}