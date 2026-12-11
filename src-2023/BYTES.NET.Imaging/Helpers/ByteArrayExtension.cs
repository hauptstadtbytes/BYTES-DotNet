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
    public static class ByteArrayExtension
    {
        /// <summary>
        /// method for converting byte[] to 'Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        /// <remarks>based on the article found at 'http://dotnet-snippets.de/snippet/bytearray-to-image-image-to-bytearray/677'</remarks>
        public static Bitmap ToBitmap(this byte[] srcData)
        {
            try
            {
                MemoryStream memStream = new MemoryStream(srcData);
                Bitmap newBitmap = (Bitmap)Bitmap.FromStream(memStream);

                return newBitmap;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting byte[] to 'BitmapImage'
        /// </summary>
        /// <param name="srcData"></param>
        public static BitmapImage ToBitmapImage(this byte[] srcData)
        {
            try
            {
                BitmapImage outputValue = new BitmapImage();
                MemoryStream memStream = new MemoryStream(srcData);
                BitmapImage withBlock = outputValue;

                withBlock.BeginInit();
                withBlock.StreamSource = memStream;
                withBlock.EndInit();

                return outputValue;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting byte[] to 'System.Drawing.Image'
        /// </summary>
        /// <param name="srcData"></param>
        /// <remarks>based on the article found at 'http://dotnet-snippets.de/snippet/bytearray-to-image-image-to-bytearray/677'</remarks>
        public static Image CastByteToImage(byte[] srcData)
        {
            try
            {
                MemoryStream memStream = new MemoryStream(srcData);
                Image outputValue = Image.FromStream(memStream);

                return outputValue;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
