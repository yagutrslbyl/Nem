namespace Nem.Utilities
{
    public static class ImageUpload
    {
        public static async Task<string> UploadImage(this IFormFile file, IWebHostEnvironment _env, string path)
        {
            if (file.ContentType.Contains("image/"))
            {
                string fileName = Guid.NewGuid() + "_" + file.FileName;
                string fullPath = Path.Combine(_env.WebRootPath, path, fileName);
                if (file.Length > 2 * 1024 * 1024)
                {
                    return "File size exceeds limits";

                }
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                if (file == null)
                    return null;
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                return fileName;
            }
            else
            {
                return "Invalid fileType!";
            }
            
        }
    }
}
