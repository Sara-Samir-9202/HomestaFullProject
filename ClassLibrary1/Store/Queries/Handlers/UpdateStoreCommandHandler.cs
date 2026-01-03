using HomeFinish.Application.Store.Commands;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace HomeFinish.Application.Store.Handlers
{
    public class UpdateStoreCommandHandler : IRequestHandler<UpdateStoreCommand, StoreDto>
    {
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<HomeFinish.Domain.Entities.User> _userManager;

        public UpdateStoreCommandHandler(IStoreRepository storeRepository, UserManager<HomeFinish.Domain.Entities.User> userManager)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
        }

        public async Task<StoreDto> Handle(UpdateStoreCommand request, CancellationToken cancellationToken)
        {
            var store = await _storeRepository.GetByIdAsync(request.StoreId);

            // التحقق من أن المتجر يخص نفس الـ Seller
            if (store.SellerId != request.SellerId)
                throw new Exception("غير مصرح لك بتعديل هذا المتجر");

            store.Name = request.Name;
            store.Phone = request.Phone;
            store.Email = request.Email;
            store.Address = request.Address;
            store.WorkingHours = request.WorkingHours;
            store.HasWhatsapp = request.HasWhatsapp;
            store.HasSms = request.HasSms;
            store.UpdatedAt = DateTime.Now;

            _storeRepository.Update(store);
            await _storeRepository.SaveAsync();

            var user = await _userManager.FindByIdAsync(store.SellerId);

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
                SellerName = user?.UserName
            };
        }
    }
}