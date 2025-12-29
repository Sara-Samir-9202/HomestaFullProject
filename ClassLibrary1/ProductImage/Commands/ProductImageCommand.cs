using MediatR;
using Microsoft.AspNetCore.Http;

public record ProductImageCommand(int ProductId, List<IFormFile> Images) : IRequest<List<string>>;
