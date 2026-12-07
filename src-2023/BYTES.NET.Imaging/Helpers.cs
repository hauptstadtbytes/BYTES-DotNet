using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Drawing;

namespace BYTES.NET.Imaging
{
    /// <summary>
    /// class containing various methods to convert image classes 
    /// </summary>
    public class Helpers
    {

        #region public methods

        /// <summary>
        /// method for converting a 'Bitmap' to byte array
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks>based on the thread on 'http://stackoverflow.com/questions/12961144/how-to-convert-system-drawing-image-to-byte-array'</remarks>
        public static byte[] CastBitmapToByte(Bitmap srcData)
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
        /// method for converting a byte array to 'Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks>based on the article found at 'http://dotnet-snippets.de/snippet/bytearray-to-image-image-to-bytearray/677'</remarks>
        public static Bitmap CastByteToBitmap(byte[] srcData)
        {
            try
            {
                MemoryStream memStream = new MemoryStream(srcData);
                Bitmap newBitmap = (Bitmap) Bitmap.FromStream(memStream);

                return newBitmap;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting a byte array to 'BitmapImage'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static BitmapImage CastByteToBitmapImage(byte[] srcData)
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
        /// method for converting a 'BitmapImage' to byte array
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static byte[] CastBitmapImageToByte(BitmapImage srcData)
        {
            try
            {
                return CastBitmapToByte(CastBitmapImageToBitmap(srcData));
            }
            catch (Exception ex)
            {
                return null;
            }
        }



        /// <summary>
        /// method for converting a 'System.Drawing.Image' to Byte()
        /// </summary>
        /// <param name="srcData"></param>
        /// <param name="srcFormat"></param>
        /// <returns></returns>
        /// <remarks>based on the article found at 'http://dotnet-snippets.de/snippet/bytearray-to-image-image-to-bytearray/677'</remarks>
        public static byte[] CastImageToByte(System.Drawing.Image srcData, System.Drawing.Imaging.ImageFormat srcFormat = null/* TODO Change to default(_) if this is not a reference type */)
        {
            try
            {
                if (srcFormat == null)
                {
                    srcFormat = System.Drawing.Imaging.ImageFormat.Png;
                }
                    
                MemoryStream memStream = new MemoryStream();

                srcData.Save(memStream, srcFormat);
                memStream.Flush();

                return memStream.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// method for converting a Byte() to 'System.Drawing.Image'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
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

        /// <summary>
        /// method for converting 'BitmapImage' to 'System.Drawing.Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public static Bitmap CastBitmapImageToBitmap(BitmapImage srcData)
        {
            try
            {
                MemoryStream memStream = new MemoryStream();
                BitmapEncoder imgEncoder = new PngBitmapEncoder();
                BitmapEncoder withBlock = imgEncoder;

                withBlock.Frames.Add(BitmapFrame.Create(srcData));
                withBlock.Save(memStream);

                Bitmap outputValue = new Bitmap(memStream);

                return outputValue;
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
        public static BitmapImage CastBitmapToBitmapImage(System.Drawing.Bitmap srcData)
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
        public static BitmapSource CastBitmapToBitmapSource(System.Drawing.Bitmap srcData)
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

        /// <summary>
        /// method for converting a 'BitmapSource' to 'System.Drawing.Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        /// <returns></returns>
        /// <remarks>based on the article found at 'http://stackoverflow.com/questions/2284353/is-there-a-good-way-to-convert-between-bitmapsource-and-bitmap'</remarks>
        public static Bitmap CastBitmapSourceToBitmap(BitmapSource srcData)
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

        #endregion
    }
}
