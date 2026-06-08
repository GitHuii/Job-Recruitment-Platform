using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace JobRecruitment.API.Helpers
{
    public static class FileHelper
    {
        private static readonly byte[] Jpeg = new byte[] { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] Png = new byte[] { 0x89, 0x50, 0x4E, 0x47 };
        private static readonly byte[] Pdf = new byte[] { 0x25, 0x50, 0x44, 0x46 };
        private static readonly byte[] Doc = new byte[] { 0xD0, 0xCF, 0x11, 0xE0 };
        private static readonly byte[] Docx = new byte[] { 0x50, 0x4B, 0x03, 0x04 };

        public static bool IsValidImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;

            using var stream = file.OpenReadStream();
            var headerBytes = new byte[4];
            stream.Read(headerBytes, 0, 4);

            return headerBytes.Take(3).SequenceEqual(Jpeg) || headerBytes.SequenceEqual(Png);
        }

        public static bool IsValidCv(IFormFile file)
        {
            if (file == null || file.Length == 0) return false;

            using var stream = file.OpenReadStream();
            var buffer = new byte[128];
            int bytesRead = stream.Read(buffer, 0, (int)System.Math.Min(128, file.Length));
            if (bytesRead < 4) return false;

            // Check if %PDF signature exists in the first few bytes (up to index 10)
            bool isPdf = false;
            for (int i = 0; i <= bytesRead - 4 && i <= 10; i++)
            {
                if (buffer[i] == Pdf[0] && buffer[i + 1] == Pdf[1] && buffer[i + 2] == Pdf[2] && buffer[i + 3] == Pdf[3])
                {
                    isPdf = true;
                    break;
                }
            }

            if (isPdf) return true;

            var first4Bytes = buffer.Take(4).ToArray();
            return first4Bytes.SequenceEqual(Doc) || first4Bytes.SequenceEqual(Docx);
        }

        public static string GetExtensionFromMagicBytes(byte[] bytes)
        {
            if (bytes.Length < 4) return string.Empty;

            if (bytes.Take(3).SequenceEqual(Jpeg)) return ".jpg";
            if (bytes.SequenceEqual(Png)) return ".png";

            for (int i = 0; i <= bytes.Length - 4 && i <= 10; i++)
            {
                if (bytes[i] == Pdf[0] && bytes[i + 1] == Pdf[1] && bytes[i + 2] == Pdf[2] && bytes[i + 3] == Pdf[3])
                    return ".pdf";
            }

            var first4Bytes = bytes.Take(4).ToArray();
            if (first4Bytes.SequenceEqual(Doc)) return ".doc";
            if (first4Bytes.SequenceEqual(Docx)) return ".docx";

            return string.Empty;
        }
    }
}
