using SkiaSharp;

namespace Framework.Utils
{
    public class ImageManager
    {
        public static bool AreImagesEqual(SKBitmap img1, SKBitmap img2)
        {
            if (img1.Width != img2.Width || img1.Height != img2.Height)
                return false;

            for (int y = 0; y < img1.Height; y++)
            {
                for (int x = 0; x < img1.Width; x++)
                {
                    if (img1.GetPixel(x, y) != img2.GetPixel(x, y))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static SKBitmap LoadBitmapFromBytes(byte[] bytes)
        {
            using var stream = new SKMemoryStream(bytes);
            var bitmap = SKBitmap.Decode(stream);
            
            if (bitmap == null)
            {
                throw new ArgumentException("Не удалось загрузить изображение из массива байт.");
            }
            return bitmap;
        }

        public static SKBitmap LoadBitmapFromBase64(string base64String)
        {
            var bytes = Convert.FromBase64String(base64String);

            return LoadBitmapFromBytes(bytes);
        }
    }
}
