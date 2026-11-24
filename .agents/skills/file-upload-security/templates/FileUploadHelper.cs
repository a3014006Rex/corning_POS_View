using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Http;

namespace Application.Uploads
{
    public static class FileUploadHelper
    {
        public static string? ValidateMetadata(
            IFormFile? file,
            IReadOnlySet<string> allowedExtensions,
            long maxBytes)
        {
            if (file is null || file.Length == 0)
            {
                return "請選擇檔案";
            }

            if (file.Length > maxBytes)
            {
                return "檔案大小超過限制";
            }

            if (!allowedExtensions.Contains(Path.GetExtension(file.FileName)))
            {
                return "不支援的檔案格式";
            }

            return null;
        }
    }
}
