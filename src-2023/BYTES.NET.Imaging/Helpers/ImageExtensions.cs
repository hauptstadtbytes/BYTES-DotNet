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
    public static class ImageExtensions
    {
        /// <summary>
        /// method for converting a 'System.Drawing.Image' to byte[]
        /// </summary>
        /// <param name="srcData"></param>
        /// <param name="srcFormat"></param>
        /// <remarks>based on the article found at 'http://dotnet-snippets.de/snippet/bytearray-to-image-image-to-bytearray/677'</remarks>
        public static byte[] ToByte(this Image srcData, System.Drawing.Imaging.ImageFormat srcFormat = null)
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
    }
}
