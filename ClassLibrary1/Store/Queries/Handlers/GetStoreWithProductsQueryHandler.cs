using HomeFinish.Application.Product.DTOs;
using HomeFinish.Application.ProductImage.DTOs;
using HomeFinish.Application.Store.DTOs;
using HomeFinish.Application.Store.Queries;
using HomeFinish.Domain.Shared.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HomeFinish.Application.Store.Handlers
{
    public class GetStoreWithProductsQueryHandler : IRequestHandler<GetStoreWithProductsQuery, StoreDetailsDto>
    {
        private readonly IStoreRepository _storeRepository;

        public GetStoreWithProductsQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<StoreDetailsDto> Handle(GetStoreWithProductsQuery request, CancellationToken cancellationToken)
        {
            // جلب المتجر مع المنتجات والصور
            var store = await _storeRepository.GetStoreWithProducts(request.StoreId);

            if (store == null)
                throw new Exception("المتجر غير موجود");

            // تحويل المنتجات
            var products = store.Products.Select(p => new ProductDTO
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Rating = p.Rating,
                Quantity = p.Quantity,
                Discount = p.Discount,
                DeliveryTime = p.DeliveryTime,
                SubCategoryId = p.SubCategoryId,
                CategoryId = p.CategoryId,
                StoreId = p.StoreId,
                Colors = p.Colors.Select(c => c.Color).ToList(),

                // هنا حنجيب صور المنتج كـ List<string> داخل ProductImageDto
                // لو تحبي ممكن تضيفي ProductImageDto مباشرة
            }).ToList();

            // تحويل ProductImages لكل منتج
            var productImages = store.Products.Select(p => new ProductImageDto
            {
                ProductId = p.ProductId,
                Images = p.ProductImage.Select(img => new ProductImageItemDto
                {
                    // Assuming ProductImageItemDto has at least an ImageUrl property
                    ImageUrl = img.ImageUrl
                }).ToList()
            }).ToList();

            // إضافة الصور لكل منتج داخل الـ DTO
            foreach (var prod in products)
            {
                var images = productImages.FirstOrDefault(pi => pi.ProductId == prod.ProductId);
                if (images != null)
                {
                    // ممكن نضيف خاصية ImageUrls في ProductDTO لو حابة
                    // أو نخلي الصور موجودة في ProductImageDto منفصلة
                    // هنا مجرد مثال لو ضفتي ImageUrls في ProductDTO:
                    // prod.ImageUrls = images.ImageUrls;
                }
            }

            return new StoreDetailsDto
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
                SellerName = store.Seller?.UserName,

                TotalProducts = store.Products.Count,
                Products = products
            };
        }
    }
}
