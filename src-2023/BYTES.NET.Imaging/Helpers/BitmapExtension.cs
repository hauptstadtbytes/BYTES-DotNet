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
    public static class BitmapExtension
    {
        /// <summary>
        /// method for converting a 'System.Drawing.Bitmap' to byte[]
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks>based on the thread on 'http://stackoverflow.com/questions/12961144/how-to-convert-system-drawing-image-to-byte-array'</remarks>
        public static byte[] ToByteArray(this Bitmap srcData)
        {
            try
            {
                MemoryStream memStream = new MemoryStream();
                srcData.Save(memStream, System.Drawing.Imaging.ImageFormat.Bmp);

                byte[] bytes = memStream.ToArray();

                return bytes;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting 'System.Drawing.Bitmap' to 'BitmapImage'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static BitmapImage ToBitmapImage(this System.Drawing.Bitmap srcData)
        {
            try
            {
                BitmapImage outputValue = new BitmapImage();
                MemoryStream stream = new MemoryStream();

                srcData.Save(stream, System.Drawing.Imaging.ImageFormat.Png);

                BitmapImage withBlock = outputValue;
                withBlock.BeginInit();
                withBlock.StreamSource = stream;
                withBlock.EndInit();

                return outputValue;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting a 'System.Drawing.Bitmap' to 'BitmapSource'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks>based on the article found at 'http://stackoverflow.com/questions/2284353/is-there-a-good-way-to-convert-between-bitmapsource-and-bitmap'</remarks>
        public static BitmapSource ToBitmapSource(this System.Drawing.Bitmap srcData)
        {
            try
            {
                return System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(srcData.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
