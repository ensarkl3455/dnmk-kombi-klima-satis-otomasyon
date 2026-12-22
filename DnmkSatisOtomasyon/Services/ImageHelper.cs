using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace DnmkSatisOtomasyon.Services
{
    public static class ImageHelper
    {
        private static readonly ConcurrentDictionary<string, Image> _cache = new ConcurrentDictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        public static string AssetsRoot
        {
            get
            {
                string asmDir = Path.GetDirectoryName(typeof(ImageHelper).Assembly.Location);
                if (!string.IsNullOrEmpty(asmDir))
                {
                    string asmAssets = Path.Combine(asmDir, "Assets");
                    if (Directory.Exists(asmAssets)) return asmAssets;
                }

                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string direct = Path.Combine(baseDir, "Assets");
                if (Directory.Exists(direct)) return direct;

                string devPath = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Assets"));
                if (Directory.Exists(devPath)) return devPath;

                try { Directory.CreateDirectory(direct); }
                catch { }
                return direct;
            }
        }

        public static string ResolveAssetPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return null;
            if (relativePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                relativePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string clean = relativePath.Trim().TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
            string full = Path.Combine(AssetsRoot, clean);

            if (File.Exists(full + ".png")) return full + ".png";
            if (File.Exists(full)) return full;

            if (File.Exists(relativePath)) return relativePath;
            return null;
        }

        public static Image LoadImage(string relativePath, string fallbackTitle = "DNMK", int width = 220, int height = 160)
        {
            string resolved = ResolveAssetPath(relativePath);
            if (!string.IsNullOrEmpty(resolved))
            {
                string ext = Path.GetExtension(resolved).ToLowerInvariant();
                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp" || ext == ".gif")
                {
                    string key = $"{resolved}|{width}x{height}";
                    return _cache.GetOrAdd(key, _ => LoadThumbnailSafe(resolved, width, height) ?? CreatePlaceholder(fallbackTitle, width, height));
                }
            }

            string phKey = $"PH|{fallbackTitle}|{width}x{height}";
            return _cache.GetOrAdd(phKey, _ => CreatePlaceholder(fallbackTitle, width, height));
        }

        public static Image LoadLogo(bool darkBackground = true)
        {
            string file = darkBackground ? "/images/dnmk-logo-whiteglow.png" : "/images/dnmk-logo-transparent.png";
            string resolved = ResolveAssetPath(file);
            if (string.IsNullOrEmpty(resolved))
                resolved = ResolveAssetPath("/images/dnmk-logo-transparent.png");
            if (!string.IsNullOrEmpty(resolved))
            {
                return LoadImageRawSafe(resolved);
            }
            return CreatePlaceholder("DNMK", 220, 70);
        }

        public static string SaveUploadedImage(string sourceFilePath, string subFolder)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath)) return null;

            string ext = Path.GetExtension(sourceFilePath).ToLowerInvariant();
            string fileName = Guid.NewGuid().ToString("N") + ext;
            string destDir = Path.Combine(AssetsRoot, "images", subFolder);
            Directory.CreateDirectory(destDir);
            string destFull = Path.Combine(destDir, fileName);
            File.Copy(sourceFilePath, destFull, true);

            return $"/images/{subFolder}/{fileName}";
        }

        public static string GetCatalogPdfPath()
        {
            string p1 = Path.Combine(AssetsRoot, "uploads", "katalog.pdf");
            if (File.Exists(p1)) return p1;

            string p2 = Path.GetFullPath(Path.Combine(AssetsRoot, @"..\..\Katalog-Yedek Parça.pdf"));
            if (File.Exists(p2)) return p2;

            return p1;
        }

        private static Image LoadImageRawSafe(string fullPath)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using (var ms = new MemoryStream(bytes))
                using (var src = Image.FromStream(ms))
                {
                    return new Bitmap(src);
                }
            }
            catch
            {
                return null;
            }
        }

        private static Image LoadThumbnailSafe(string fullPath, int maxW, int maxH)
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(fullPath);
                using (var ms = new MemoryStream(bytes))
                using (var src = Image.FromStream(ms))
                {
                    double ratioX = (double)maxW / src.Width;
                    double ratioY = (double)maxH / src.Height;
                    double ratio = Math.Min(ratioX, ratioY);
                    if (ratio > 1.0) ratio = 1.0;

                    int newW = Math.Max(1, (int)(src.Width * ratio));
                    int newH = Math.Max(1, (int)(src.Height * ratio));

                    var bmp = new Bitmap(newW, newH);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = SmoothingMode.HighQuality;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(src, 0, 0, newW, newH);
                    }
                    return bmp;
                }
            }
            catch
            {
                return null;
            }
        }

        public static Image CreatePlaceholder(string title, int width, int height)
        {
            var bmp = new Bitmap(Math.Max(40, width), Math.Max(40, height));
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, bmp.Width, bmp.Height),
                    Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), 45F))
                {
                    g.FillRectangle(br, 0, 0, bmp.Width, bmp.Height);
                }

                string text = string.IsNullOrWhiteSpace(title) ? "DNMK" : title.Trim();
                if (text.Length > 18) text = text.Substring(0, 18) + "...";

                using (var fnt = new Font("Segoe UI Semibold", Math.Max(9F, Math.Min(13F, bmp.Width / 16F))))
                using (var brush = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(text, fnt, brush, new RectangleF(8, 8, bmp.Width - 16, bmp.Height - 16), sf);
                }
            }
            return bmp;
        }
    }
}

