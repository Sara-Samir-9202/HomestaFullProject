using Microsoft.AspNetCore.Http;
using System.IO;

namespace Project.Service.Common;

public static class FileHelper
{
    public static async Task<string> SaveFileAsync(IFormFile file, string webRootPath, string folder)
    {
        var uploadsFolder = Path.Combine(webRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(uploadsFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{folder}/{fileName}";
    }
}