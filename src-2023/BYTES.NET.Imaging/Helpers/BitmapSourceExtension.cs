using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Drawing;

namespace BYTES.NET.Imaging.Helpers
{
    public static class BitmapSourceExtension
    {
        /// <summary>
        /// method for converting a 'BitmapSource' to 'System.Drawing.Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        /// <remarks>based on the article found at 'http://stackoverflow.com/questions/2284353/is-there-a-good-way-to-convert-between-bitmapsource-and-bitmap'</remarks>
        public static Bitmap ToBitmap(this BitmapSource srcData)
        {
            try
            {
                using (MemoryStream outStream = new MemoryStream())
                {
                    BitmapEncoder enc = new BmpBitmapEncoder();

                    enc.Frames.Add(BitmapFrame.Create(srcData));
                    enc.Save(outStream);
                    outStream.Position = 0;

                    using (Bitmap temp = new Bitmap(outStream))
                    {
                        return new Bitmap(temp);
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
