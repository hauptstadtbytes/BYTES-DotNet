using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Drawing;
using System.Drawing.Imaging;
using BYTES.NET.Imaging.API;

namespace BYTES.NET.Imaging.Tests;

[TestClass]
public class TestHelpers
{
    [TestMethod]
    public void TestCastBitmapToByte()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            byte[] result = Helpers.CastBitmapToByte(source);

            Assert.IsNotNull(result);
            CollectionAssert.AreEqual(new byte[] { 0x42, 0x4D }, result.Take(2).ToArray());
        }
    }

    [TestMethod]
    public void TestCastByteToBitmap()
    {
        using (Bitmap result = Helpers.CastByteToBitmap(CreateBytes()))
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestCastImageToByte()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            byte[] result = Helpers.CastImageToByte(source);

            Assert.IsNotNull(result);
            CollectionAssert.AreEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47 }, result.Take(4).ToArray());
        }
    }

    [TestMethod]
    public void TestCastByteToImage()
    {
        using (Image result = Helpers.CastByteToImage(CreateBytes()))
        {
            AssertSameAsTestBitmap(result as Bitmap);
        }
    }

    [TestMethod]
    public void TestCastByteToBitmapImage()
    {
        AssertSameAsTestBitmap(Helpers.CastByteToBitmapImage(CreateBytes()));
    }

    [TestMethod]
    public void TestCastBitmapImageToByte()
    {
        byte[] result = Helpers.CastBitmapImageToByte(CreateTestBitmapImage());

        Assert.IsNotNull(result);
        using (MemoryStream stream = new MemoryStream(result))
        using (Bitmap bitmap = new Bitmap(stream))
        {
            AssertSameAsTestBitmap(bitmap);
        }
    }

    [TestMethod]
    public void TestCastBitmapImageToBitmap()
    {
        using (Bitmap result = Helpers.CastBitmapImageToBitmap(CreateTestBitmapImage()))
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestCastBitmapToBitmapImage()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            AssertSameAsTestBitmap(Helpers.CastBitmapToBitmapImage(source));
        }
    }

    [TestMethod]
    public void TestCastBitmapToBitmapSource()
    {
        using (Bitmap source = CreateTestBitmap())
        {
            AssertSameAsTestBitmap(Helpers.CastBitmapToBitmapSource(source));
        }
    }

    [TestMethod]
    public void TestCastBitmapSourceToBitmap()
    {
        using (Bitmap result = Helpers.CastBitmapSourceToBitmap(CreateTestBitmapImage()))
        {
            AssertSameAsTestBitmap(result);
        }
    }

    [TestMethod]
    public void TestInvalidData()
    {
        byte[] invalid = { 1, 2, 3, 4 };

        Assert.IsNull(Helpers.CastByteToBitmap(invalid));
        Assert.IsNull(Helpers.CastByteToImage(invalid));
        Assert.IsNull(Helpers.CastByteToBitmapImage(invalid));
    }

    [TestMethod]
    public void TestNull()
    {
        Assert.IsNull(Helpers.CastBitmapToByte(null));
        Assert.IsNull(Helpers.CastByteToBitmap(null));
        Assert.IsNull(Helpers.CastImageToByte(null));
        Assert.IsNull(Helpers.CastByteToImage(null));
        Assert.IsNull(Helpers.CastBitmapImageToByte(null));
        Assert.IsNull(Helpers.CastBitmapImageToBitmap(null));
        Assert.IsNull(Helpers.CastBitmapToBitmapImage(null));
        Assert.IsNull(Helpers.CastBitmapToBitmapSource(null));
        Assert.IsNull(Helpers.CastBitmapSourceToBitmap(null));
    }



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

    #endregion
}
