using HomeFinish.Application.Store.DTOs;
using MediatR;

namespace HomeFinish.Application.Store.Commands
{
      public class UpdateStoreCommand : IRequest<StoreDto>
          {
        private UpdateStoreDto dto;

        public int StoreId { get; set; }
            public string? Name { get; set; }
            public string? Phone { get; set; }
            public string? Email { get; set; }
            public string? Address { get; set; }
            public string? WorkingHours { get; set; }
            public bool HasWhatsapp { get; set; }
            public bool HasSms { get; set; }
        public string? SellerId { get; set; }

        public UpdateStoreCommand(UpdateStoreDto dto, string sellerId)
        {
            StoreId = dto.StoreId;
            Name = dto.Name;
            Phone = dto.Phone;
            Email = dto.Email;
            Address = dto.Address;
            WorkingHours = dto.WorkingHours;
            HasWhatsapp = dto.HasWhatsapp;
            HasSms = dto.HasSms;
            SellerId = sellerId;
        }

        public UpdateStoreCommand(UpdateStoreDto dto)
        {
            this.dto = dto;
        }
    }
    }