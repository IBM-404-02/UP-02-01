using System;
using System.IO;

namespace BikeShop
{
    public partial class Products
    {
        public bool HasDiscount => Discount > 0;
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
