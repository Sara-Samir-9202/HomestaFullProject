using HomeFinish.Application.Dtos.Package;
using HomeFinish.Domain.Entities;
using HomeFinish.Domain.Shared.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace HomeFinish.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackageController : ControllerBase
    {
        public readonly IPackageRepository _packageRepository;
        public readonly IPackageItemRepository _packageItemRepository;
        public PackageController(IPackageRepository packageRepository, IPackageItemRepository packageItemRepository)
        {
            _packageRepository = packageRepository;
            _packageItemRepository = packageItemRepository;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAllPackages()
        {
            var packages = await _packageRepository.GetAllAsync();

            var result = packages.Select(p => new PackageDto
            {
                Id = p.PackageId,
                Name = p.Name,
                TotalPrice = p.Price,
                ItemsCount = p.Items.Count
            }).ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPackageById(int id)
        {
            var package = await _packageRepository.GetByIdAsync(id);


            if (package == null)
            {
                return NotFound();
            }
            var result = new PackageDetails
            {
                Id = package.PackageId,
                Name = package.Name,
                TotalPrice = package.Price,
                Items = package.Items.Select(i => new PackageItemDto
                {
                    PackageItemId = i.PackageItemId,
                    Description = i.Description,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    ProductId = i.ProductId
                }).ToList()
            };
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreatePackage([FromBody] CreatePackageDto packageDto)
        {
            if(packageDto == null)
            {
                return BadRequest("Invalid Data");
            }
            var package = new Package
            {
                Name = packageDto.Name,
                Price = packageDto.Price,
                Items = packageDto.Items?.Select(i => new PackageItem
                {
                    ProductId = i.ProductId,
                    Description = i.Description,
                    Quantity = i.Quantity
                }).ToList() ?? new List<PackageItem>()
            };
            var createdPackage = await _packageRepository.AddAsync(package);
            var result = new PackageDetails
            {
                Id = createdPackage.PackageId,
                Name = createdPackage.Name,
                TotalPrice = createdPackage.Price,
                Items = createdPackage.Items.Select(i => new PackageItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name, // تأكد ان Include موجود أو Product محمّل
                    Quantity = i.Quantity,
                    Description = i.Description
                }).ToList()
            };

            return CreatedAtAction(nameof(GetPackageById),
                new { id = createdPackage.PackageId }, result);
        }
        [HttpPut("id")]
        public async Task<IActionResult> UpdatePackage(int id, [FromBody] Package package)
        {
            var existingPackage = await _packageRepository.GetByIdAsync(id);
            if (existingPackage == null)
            {
                return NotFound();
            }
            if (id != package.PackageId)
            {
                return BadRequest();
            }
            await _packageRepository.UpdateAsync(package);
            return NoContent();
        }
        [HttpDelete("id")]
        public async Task<IActionResult> DeletePackage(int id)
        {
            var existingPackage = await _packageRepository.GetByIdAsync(id);
            if (existingPackage == null)
            {
                return NotFound();
            }
            await _packageRepository.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("{packageId}/items")]
        public async Task<IActionResult> GetPackageItems(int packageId)
        {
            var existingPackage = await _packageRepository.GetByIdAsync(packageId);
            if (existingPackage == null)
            {
                return NotFound();
            }
            var items = await _packageItemRepository.GetAllAsync(packageId);
            return Ok(items);
        }
        [HttpPost("{packageId}/items")]
        public async Task<IActionResult> AddPackageItem(int packageId, [FromBody] PackageItem item)
        {
            var existingPackage = await _packageRepository.GetByIdAsync(packageId);
            if (existingPackage == null)
            {
                return NotFound();
            }
            item.PackageId = packageId;
            await _packageItemRepository.AddAsync(item);
            return CreatedAtAction(nameof(GetPackageItems), new { packageId = packageId }, item);


        }
        [HttpPut("items/{id}")]
        public async Task<IActionResult> UpdatePackageItem(int id, [FromBody] PackageItem item)
        {
            var existingItem = await _packageItemRepository.GetByIdAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }
            if (id != item.PackageItemId)
            {
                return BadRequest();
            }
            await _packageItemRepository.UpdateAsync(item);
            return NoContent();
        }
        [HttpDelete("items/{id}")]
        public async Task<IActionResult> DeletePackageItem(int id)
        {
            var existingItem = await _packageItemRepository.GetByIdAsync(id);
            if (existingItem == null)
            {
                return NotFound();
            }
            await _packageItemRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}