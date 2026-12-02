using SkiaSharp;
using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace ShareX.ScreenCaptureLib;

// The HDR pipeline and JPEG encoder use straight-alpha BGRA, as does Format32bppArgb.
internal static class HdrBitmapInterop
{
    public static SKBitmap ToSkia(Bitmap source)
    {
        SKImageInfo info = CreateInfo(source.Width, source.Height);
        SKBitmap result = new SKBitmap(info);
        try
        {
            BitmapData pixels = source.LockBits(new Rectangle(0, 0, source.Width, source.Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                using SKPixmap pixmap = new SKPixmap(info, pixels.Scan0, pixels.Stride);
                if (!pixmap.ReadPixels(info, result.GetPixels(), result.RowBytes))
                {
                    throw new InvalidOperationException("Could not copy the HDR screenshot to Skia.");
                }
            }
            finally
            {
                source.UnlockBits(pixels);
            }

            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    public static Bitmap ToDrawing(SKBitmap source)
    {
        Bitmap result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        try
        {
            BitmapData pixels = result.LockBits(new Rectangle(0, 0, result.Width, result.Height),
                ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                using SKPixmap pixmap = source.PeekPixels();
                if (!pixmap.ReadPixels(CreateInfo(source.Width, source.Height), pixels.Scan0, pixels.Stride))
                {
                    throw new InvalidOperationException("Could not read the SDR screenshot pixels.");
                }
            }
            finally
            {
                result.UnlockBits(pixels);
            }

            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private static SKImageInfo CreateInfo(int width, int height) =>
        new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
}
