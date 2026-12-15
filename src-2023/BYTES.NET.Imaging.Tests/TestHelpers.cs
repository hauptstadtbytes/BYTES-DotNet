using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using BYTES.NET.Imaging.Helpers;

namespace BYTES.NET.Imaging.Tests;

[TestClass]
public class TestHelpers
{
    #region tests

    [TestMethod]
    public void TestBitmapToByte()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            AssertSameAsTestBitmap(source.ToByte());
        }
    }

    [TestMethod]
    public void TestByteToBitmap()
    {
        using (Bitmap result = CreateBytes().ToBitmap())
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestImageToByte()
    {
        using (Bitmap bitmap = CreateTestBitmap())
        {
            Image source = bitmap;   // statischer Typ Image -> Image-Überladung
            AssertSameAsTestBitmap(source.ToByte());
        }
    }

    [TestMethod]
    public void TestByteToImage()
    {
        using (Image result = CreateBytes().ToImage())
        {
            AssertSameAsTestBitmap(result as Bitmap);
        }
    }

    [TestMethod]
    public void TestByteToBitmapImage()
    {
        AssertSameAsTestBitmap(CreateBytes().ToBitmapImage());
    }

    [TestMethod]
    public void TestBitmapImageToByte()
    {
        byte[] result = CreateTestBitmapImage().ToByte();

        Assert.IsNotNull(result);
        using (MemoryStream stream = new MemoryStream(result))
        using (Bitmap bitmap = new Bitmap(stream))
        {
            AssertSameAsTestBitmap(bitmap);
        }
    }

    [TestMethod]
    public void TestBitmapImageToBitmap()
    {
        using (Bitmap result = CreateTestBitmapImage().ToBitmap())
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestBitmapToBitmapImage()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            AssertSameAsTestBitmap(source.ToBitmapImage());
        }
    }

    [TestMethod]
    public void TestBitmapToBitmapSource()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            AssertSameAsTestBitmap(source.ToBitmapSource());
        }
    }

    [TestMethod]
    public void TestBitmapSourceToBitmap()
    {
        using (Bitmap result = CreateTestBitmapImage().ToBitmap())
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestInvalidData()
    {
        byte[] invalid = { 1, 2, 3, 4 };

        Assert.IsNull(invalid.ToBitmap());
        Assert.IsNull(invalid.ToImage());
        Assert.IsNull(invalid.ToBitmapImage());
    }

    [TestMethod]
    public void TestNull()
    { 
        Assert.IsNull(((Bitmap) null).ToByte());
        Assert.IsNull(((byte[]) null).ToBitmap());
        Assert.IsNull(((Image) null).ToByte());
        Assert.IsNull(((byte[]) null).ToImage());
        Assert.IsNull(((BitmapImage) null).ToByte());
        Assert.IsNull(((BitmapImage) null).ToBitmap());
        Assert.IsNull(((Bitmap) null).ToBitmapImage());  
        Assert.IsNull(((Bitmap) null).ToBitmapSource());   
        Assert.IsNull(((BitmapSource) null).ToBitmap());
    }

    #endregion



    #region create test image methods

    private static Bitmap CreateTestBitmap()
    {
        Bitmap bitmap = new Bitmap(2, 2, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        bitmap.SetPixel(0, 0, System.Drawing.Color.Red);
        bitmap.SetPixel(1, 0, System.Drawing.Color.Lime);
        bitmap.SetPixel(0, 1, System.Drawing.Color.Blue);
        bitmap.SetPixel(1, 1, System.Drawing.Color.White);
        return bitmap;
    }

    private static byte[] CreateBytes()
    {
        using (Bitmap bitmap = CreateTestBitmap())
        using (MemoryStream stream = new MemoryStream())
        {
            bitmap.Save(stream, ImageFormat.Tiff);
            return stream.ToArray();
        }
    }

    private static BitmapImage CreateTestBitmapImage()
    {
        using (MemoryStream stream = new MemoryStream(CreateBytes()))
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            return image;
        }
    }

    #endregion


    #region helper methods

    private static void AssertSameAsTestBitmap(Bitmap actual)
    {
        Assert.IsNotNull(actual, "Conversion returned null");

        using (Bitmap expected = CreateTestBitmap())
        {
            Assert.AreEqual(expected.Width, actual.Width);
            Assert.AreEqual(expected.Height, actual.Height);

            for (int x = 0; x < expected.Width; x++)
            {
                for (int y = 0; y < expected.Height; y++)
                {
                    Assert.AreEqual(expected.GetPixel(x, y).ToArgb(),
                            actual.GetPixel(x, y).ToArgb(),
                            "Pixel (" + x + ", " + y + ")");
                }
            }
        }
    }

    private static void AssertSameAsTestBitmap(BitmapSource actual)
    {
        Assert.IsNotNull(actual, "Conversion returned null");

        using (MemoryStream stream = new MemoryStream())
        {
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(actual));
            encoder.Save(stream);
            stream.Position = 0;

            using (Bitmap bitmap = new Bitmap(stream))
            {
                AssertSameAsTestBitmap(bitmap);
            }
        }
    }

    private static void AssertSameAsTestBitmap(byte[] actual)
    {
        Assert.IsNotNull(actual, "Conversion returned null");
        Assert.IsTrue(actual.Length > 0, "Byte array is empty");

        using (MemoryStream stream = new MemoryStream(actual))
        using (Bitmap decoded = new Bitmap(stream))
        {
            AssertSameAsTestBitmap(decoded);
        }
    }

    #endregion
}
