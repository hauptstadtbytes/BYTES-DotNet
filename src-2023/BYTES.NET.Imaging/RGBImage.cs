using BYTES.NET.Imaging.API;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BYTES.NET.Imaging
{
    /// <summary>
    /// class storing a RGB image as a collectiong of GrayscaleImages
    /// </summary>
    public class RGBImage: IImage
    {

        #region private properties

        private string _name = Guid.NewGuid().ToString();

        private GraylevelImage _red = null;
        private GraylevelImage _green = null;
        private GraylevelImage _blue = null;

        #endregion


        #region public properties

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        #endregion


        #region constructors

        /// <summary>
        /// default new instance method
        /// </summary>
        /// <param name="red"></param>
        /// <param name="green"></param>
        /// <param name="blue"></param>
        public RGBImage(ref GraylevelImage red, ref GraylevelImage green, ref GraylevelImage blue)
        {
            _red = red;
            _green = green;
            _blue = blue;
        }

        #endregion


        #region public methods

        /// <summary>
        /// method returning the BitmapSource for displaying the image
        /// </summary>
        /// <returns></returns>
        public BitmapSource GetBitmapSource()
        {
            int[,] redValues = _red.Values;
            int[,] greenValues = _green.Values;
            int[,] blueValues = _blue.Values;

            int width = _red.Width;
            int Height = _red.Height;

            int stride = width * 3;
            int numPaddingBytes = 0;

            while (true)
            {
                numPaddingBytes = stride % 4;
                if ((stride % 4) == 0)
                {
                    break;
                }
                    
                stride += 1;
                numPaddingBytes += 1;
            }

            byte[] bits = new byte[(stride - numPaddingBytes) * Height - 1 + 1];

            for (int col = 0; col <= width - 1; col++)
            {
                for (int row = 0; row <= Height - 1; row++)
                {
                    int pos = row * (stride - numPaddingBytes) + col * 3;

                    bits[pos] = (byte) redValues[col, row];
                    bits[pos + 1] = (byte) greenValues[col, row];
                    bits[pos + 2] = (byte) blueValues[col, row];
                }
            }

            return BitmapSource.Create(width, Height, 0, 0, PixelFormats.Rgb24, null, bits, stride);
        }

        #endregion
    }
}