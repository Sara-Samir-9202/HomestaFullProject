using HomeFinish.Application.ProductImage.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

public record ProductImageCommand(int ProductId, List<IFormFile> Images)
    : IRequest<List<CreatedProductImageDto>>;
