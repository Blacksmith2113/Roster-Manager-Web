namespace WebApp.Helpers {
    public static class ImageHelper {
        public const long MaxImageSizeBytes = 2 * 1024 * 1024; // 2 MB

        private static readonly string[] AllowedContentTypes = {
            "image/jpeg", "image/png", "image/gif", "image/webp"
        };

        /// <summary>
        /// Checks an uploaded file and returns an error message, or null when the file is valid.
        /// </summary>
        public static string? Validate(IFormFile file) {
            if (file.Length == 0) {
                return "The selected file is empty.";
            }
            if (file.Length > MaxImageSizeBytes) {
                return "The image can't be larger than 2 MB.";
            }
            if (!AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant())) {
                return "Only JPG, PNG, GIF and WEBP images are allowed.";
            }
            return null;
        }

        public static byte[] ToBytes(IFormFile file) {
            using var ms = new MemoryStream();
            file.CopyTo(ms);
            return ms.ToArray();
        }

        /// <summary>
        /// Builds a data URL for an <c>img</c> tag, or returns null when there is no image.
        /// </summary>
        public static string? ToDataUrl(byte[]? image) {
            if (image is null || image.Length == 0) {
                return null;
            }
            return $"data:{DetectContentType(image)};base64,{Convert.ToBase64String(image)}";
        }

        private static string DetectContentType(byte[] image) {
            if (image.Length >= 3 && image[0] == 0xFF && image[1] == 0xD8 && image[2] == 0xFF) return "image/jpeg";
            if (image.Length >= 4 && image[0] == 0x89 && image[1] == 0x50 && image[2] == 0x4E && image[3] == 0x47) return "image/png";
            if (image.Length >= 3 && image[0] == 0x47 && image[1] == 0x49 && image[2] == 0x46) return "image/gif";
            if (image.Length >= 12 && image[8] == 0x57 && image[9] == 0x45 && image[10] == 0x42 && image[11] == 0x50) return "image/webp";
            return "application/octet-stream";
        }
    }
}
