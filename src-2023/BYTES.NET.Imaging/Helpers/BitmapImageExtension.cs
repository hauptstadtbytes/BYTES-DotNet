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
    public static class BitmapImageExtension
    {
        /// <summary>
        /// method for converting 'BitmapImage' to 'System.Drawing.Bitmap'
        /// </summary>
        /// <param name="srcData"></param>
        public static Bitmap ToBitmap(this BitmapImage srcData)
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
        /// method for converting 'BitmapImage' to byte[]
        /// </summary>
        /// <param name="srcData"></param>
        public static byte[]? ToByteArray(this BitmapImage srcData)
        {
            try
            {
                using Bitmap? bitmap = srcData.ToBitmap();
                return bitmap?.ToByteArray();
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}