using HomeFinish.Application.Product.DTOs;
using MediatR;

public record UpdateProductCommand(
    int productId,
    CreateProductDTO Product   // reuse create DTO
) : IRequest<ProductDTO>;
