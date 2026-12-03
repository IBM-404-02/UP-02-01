using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace BikeShop
{
    public partial class Products
    {
        public bool HasDiscount => Discount > 0;
        public BitmapSource PhotoImage => ReadImage(PhotoPath);

        internal static BitmapSource ReadImage(string path)
        {
            // Загружаем изображение в память, чтобы файл можно было заменить.
            using (var stream = File.OpenRead(path))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
                return image;
            }
        }
        public bool HasLargeDiscount => Discount > 15;
        public decimal FinalPrice => Math.Round(Price * (100m - Discount) / 100m, 2,
            MidpointRounding.AwayFromZero);

        public string PhotoPath
        {
            get
            {
                string directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
                if (!string.IsNullOrWhiteSpace(Photo))
                {
                    string path = Path.Combine(directory, Path.GetFileName(Photo));
                    if (File.Exists(path))
                        return path;
                }
                return Path.Combine(directory, "picture.png");
            }
        }
    }
}
