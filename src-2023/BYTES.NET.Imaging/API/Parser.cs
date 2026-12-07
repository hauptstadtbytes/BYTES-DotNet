using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BYTES.NET.Imaging.API
{
    /// <summary>
    /// parser class to convert images into Graylevel/ RGBImages
    /// </summary>
    public class Parser
    {
        #region public methods

        /// <summary>
        /// Load an image and parse it
        /// </summary>
        /// <param name="diskPath"></param>
        /// <returns>array of IImages (Grayscale or RGB)</returns>
        public static IImage[] Load(string diskPath)
        {
            List<IImage> output = new List<IImage>();

            using (FileStream stream = File.OpenRead(diskPath))
            {
                BitmapDecoder decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat,
                    BitmapCacheOption.OnLoad);

                for (int i = 0; i < decoder.Frames.Count; i++)
                {
                    BitmapFrame frame = decoder.Frames[i];
                    string suffix = "";
                    if(decoder.Frames.Count > 1)
                    {
                        suffix = "(Frame " + i + ")";
                    }

                    if (IsGrayscale(frame))
                    {
                        output.Add(ReadGray(frame, "Frame " + i));
                    }
                    else
                    {
                        AddColor(frame, suffix, output);
                    }
                }
            }

            return output.ToArray();
        }

        #endregion


        #region private methods

        private static bool IsGrayscale(BitmapSource source)
        {
            PixelFormat format = source.Format;

            if (format == PixelFormats.BlackWhite || format == PixelFormats.Gray2 ||
                format == PixelFormats.Gray4 || format == PixelFormats.Gray8 ||
                format == PixelFormats.Gray16 || format == PixelFormats.Gray32Float)
            {
                return true;
            }

            if(source.Palette == null) 
            { 
                return false;
            }

            foreach(System.Windows.Media.Color c in source.Palette.Colors)
            {
                if (c.R != c.G || c.G != c.B)
                {
                    return false;
                }
            }

            return true;
        }

        private static GraylevelImage ReadGray(BitmapSource source, string name)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int[,] values = new int[width, height];

            if (source.Format == PixelFormats.Gray16 || source.Format == PixelFormats.Gray32Float
                || source.Format.BitsPerPixel > 32)
            {
                ushort[] pixels = CopyPixels<ushort>(Convert(source, PixelFormats.Gray16), 1);
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        values[x, y] = pixels[y * width + x];
                    }
                }           
            }
            else if (source.Palette != null && source.Format != PixelFormats.BlackWhite
                     && source.Format != PixelFormats.Gray2 && source.Format != PixelFormats.Gray4
                     && source.Format != PixelFormats.Gray8)
            {
                byte[] pixels = CopyPixels<byte>(Convert(source, PixelFormats.Bgr24), 3);

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        values[x, y] = pixels[(y * width + x) * 3];
                    }
                }          
            }
            else
            {
                byte[] pixels = CopyPixels<byte>(Convert(source, PixelFormats.Gray8), 1);

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        values[x, y] = pixels[y * width + x];
                    }
                }            
            }

            return new GraylevelImage(values) { Name = name };
        }

        private static void AddColor(BitmapSource source, string suffix, List<IImage> output)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;

            int[,] redValues = new int[width, height];
            int[,] greenValues = new int[width, height];
            int[,] blueValues = new int[width, height];

            bool is16Bit = source.Format.BitsPerPixel >= 48;

            if (is16Bit)
            {
                ushort[] pixels = CopyPixels<ushort>(Convert(source, PixelFormats.Rgb48), 3);

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        int index = (y * width + x) * 3;
                        redValues[x, y] = pixels[index];
                        greenValues[x, y] = pixels[index + 1];
                        blueValues[x, y] = pixels[index + 2];
                    }
                }
            }
            else
            {
                byte[] pixels = CopyPixels<byte>(Convert(source, PixelFormats.Bgr24), 3);

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        int index = (y * width + x) * 3;
                        blueValues[x, y] = pixels[index];
                        greenValues[x, y] = pixels[index + 1];
                        redValues[x, y] = pixels[index + 2];
                    }
                }
            }

            GraylevelImage red = new GraylevelImage(redValues) { Name = "The red channel" + suffix };
            GraylevelImage green = new GraylevelImage(greenValues) { Name = "The green channel" + suffix };
            GraylevelImage blue = new GraylevelImage(blueValues) { Name = "The blue channel" + suffix };

            output.Add(red);
            output.Add(green);
            output.Add(blue);
            output.Add(new RGBImage(ref red, ref green, ref blue) { Name = "The RGB image" + suffix });
        }

        private static BitmapSource Convert(BitmapSource source, PixelFormat target)
        {
            if(source.Format == target)
            {
                return source;
            }
            else
            {
                return new FormatConvertedBitmap(source, target, null, 0);
            }
        }

        private static T[] CopyPixels<T>(BitmapSource source, int channels) where T : struct
        {
            T[] pixels = new T[source.PixelWidth * source.PixelHeight * channels];
            int stride = (source.PixelWidth * source.Format.BitsPerPixel + 7) / 8;
            source.CopyPixels(pixels, stride, 0);
            return pixels;
        }

        #endregion
    }
}