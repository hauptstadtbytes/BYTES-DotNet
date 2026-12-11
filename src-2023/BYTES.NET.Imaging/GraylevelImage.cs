using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BYTES.NET.Math.Statistics;
using BYTES.NET.Imaging.API;

namespace BYTES.NET.Imaging
{
    /// <summary>
    /// class storing a graylevel image as a matrix
    /// </summary>
    public class GraylevelImage: IImage
    {
        #region private properties

        private string _name = Guid.NewGuid().ToString();
        private int[,] _pxValues = null;
        private MatrixDataExtension<int> _pxStatistics = null;

        #endregion


        #region public properties

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public int[,] Values { get => _pxValues; }

        public MatrixDataExtension<int> Statistics { get => _pxStatistics; }

        public int Width { get => _pxStatistics.xLength; }
        public int Height { get => _pxStatistics.yLength; }

        #endregion


        #region constructors

        /// <summary>
        /// default new instance method
        /// </summary>
        /// <param name="px"></param>
        public GraylevelImage(int[,] px)
        {
            _pxValues = px;
            _pxStatistics = new MatrixDataExtension<int>(_pxValues);
        }

        /// <summary>
        /// overloaded new instance method
        /// </summary>
        /// <param name="values"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public GraylevelImage(int[] values, int width, int height)
        {
            int[,] pxValues = new int[width, height];

            for (int col = 0; col <= width - 1; col += 1)
            {
                for (int row = 0; row <= height - 1; row += 1)
                {
                    pxValues[col, row] = values[col * height + row];
                }                   
            }

            _pxValues = pxValues;
            _pxStatistics = new MatrixDataExtension<int>(_pxValues);
        }

        #endregion


        #region public methods

        /// <summary>
        /// method returning a binary sample image
        /// </summary>
        /// <returns></returns>
        public static GraylevelImage SampleBinary()
        {
            int counter = 0;

            int[,] values = new int[99, 99];

            for (int col = 0; col <= 99; col += 1)
            {
                for (int row = 0; row <= 99; row += 1)
                {
                    counter += 1;

                    if (counter % 4 == 0)
                        values[col, row] = 1;
                    else
                        values[col, row] = 0;
                }
            }

            return new GraylevelImage(values);
        }

        /// <summary>
        /// method returning an 8-bit sample image
        /// </summary>
        /// <returns></returns>
        public static GraylevelImage Sample8Bit()
        {
            int[,] values = new int[16, 16];

            for (int col = 0; col <= 16; col += 1)
            {
                for (int row = 0; row <= 16; row += 1)
                {
                   values[col, row] = col * row;
                }
            }

            return new GraylevelImage(values);
        }

        /// <summary>
        /// method returning a 16-bit sample image
        /// </summary>
        /// <returns></returns>
        public static GraylevelImage Sample16Bit()
        {
            int[,] values = new int[255, 255];

            for (int col = 0; col <= 255; col += 1)
            {
                for (int row = 0; row <= 255; row += 1)
                {
                    values[col, row] = col * row;
                }
            }

            return new GraylevelImage(values);
        }

        /// <summary>
        /// method returning the BitmapSource for displaying the image
        /// </summary>
        /// <returns></returns>
        /// <remarks>based on the article found at 'http://www.i-programmer.info/programming/wpf-workings/500-bitmapsource-wpf-bitmaps-1.html?start=1'</remarks>
        public BitmapSource GetBitmapSource()
        {
            PixelFormat imgFormat = PixelFormats.Gray8;

            int stride = this.Statistics.xLength + (this.Statistics.xLength) % 4;
            byte[] bits = new byte[this.Height * stride - 1];

            for (int col = 0; col <= this.Width - 1; col += 1)
            {
                for (int row = 0; row <= this.Height - 1; row += 1)
                {
                    switch (this.Statistics.Maximum)
                    {
                        case object _ when this.Statistics.Maximum <= 1:
                        {
                            bits[col + row * stride] = System.Convert.ToByte(Values[col, row] * 255);
                            break;
                        }

                        case object _ when 2 <= this.Statistics.Maximum && this.Statistics.Maximum <= 255:
                        {
                            bits[col + row * stride] = System.Convert.ToByte(Values[col, row]);
                            break;
                        }

                        case object _ when this.Statistics.Maximum > 255:
                        {
                            bits[col + row * stride] = System.Convert.ToByte((Values[col, row] - this.Statistics.Minimum) / (double)(this.Statistics.Maximum - this.Statistics.Minimum) * 255); // add the scaled value
                            break;
                        }
                    }
                }
            }

            return BitmapSource.Create(this.Width, this.Height, 0, 0, imgFormat, null, bits, stride);
        }

        #endregion
    }
}
