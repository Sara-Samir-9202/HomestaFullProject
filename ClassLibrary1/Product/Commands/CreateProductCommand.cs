using HomeFinish.Application.Product.DTOs;
using MediatR;

public record CreateProductCommand(CreateProductDTO Product)
    : IRequest<ProductDTO>;
