using HomeFinish.Domain.Shared.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace HomeFinish.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;

        public FileStorageService()
        {
            // تحديد مسار رفع الصور
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            // إنشاء المجلد لو مش موجود
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        // حفظ الملف كـ byte[] وإرجاع المسار النسبي
        public async Task<string> SaveFileAsync(byte[] fileBytes, string extension)
        {
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadPath, fileName);

            await File.WriteAllBytesAsync(filePath, fileBytes);

            // إرجاع المسار النسبي للـ wwwroot
            return $"images/{fileName}";
        }
    }
}

