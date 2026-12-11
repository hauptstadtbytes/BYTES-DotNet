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
using BYTES.NET.Imaging;
using BYTES.NET.Imaging.API;

namespace BYTES.NET.Imaging.Tests;

[TestClass]
public class TestParser
{
    private string path;

    [TestInitialize]
    public void Init()
    {
        path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".tiff");
    } 

    [TestCleanup]
    public void Cleanup() 
    { 
        if (File.Exists(path)) File.Delete(path); 
    }

    [TestMethod]
    public void TestLoadGrayscale8Bit()
    {
        byte[] values = new byte[] { 0, 85, 170, 255 };
        Save(BitmapSource.Create(2, 2, 96, 96, PixelFormats.Gray8, null, values, 2));

        IImage[] result = Parser.Load(path);

        Assert.AreEqual(1, result.Length);
        GraylevelImage gray = result[0] as GraylevelImage;

        PrintValuesArray(gray.Values);

        Assert.IsNotNull(gray, "Expected a GraylevelImage");
        Assert.AreEqual("Frame 0", gray.Name);
        Assert.AreEqual(0, gray.Values[0, 0]);
        Assert.AreEqual(85, gray.Values[1, 0]);
        Assert.AreEqual(170, gray.Values[0, 1]);
        Assert.AreEqual(255, gray.Values[1, 1]);
    }

    [TestMethod]
    public void TestLoadGray16Bit()
    {
        ushort[] values = new ushort[] { 0, 21845, 43690, 65535 };
        Save(BitmapSource.Create(2, 2, 96, 96, PixelFormats.Gray16, null, values, 4));

        GraylevelImage gray = (GraylevelImage)Parser.Load(path)[0];

        PrintValuesArray(gray.Values);

        Assert.AreEqual(21845, gray.Values[1, 0]);
        Assert.AreEqual(65535, gray.Values[1, 1]);
    }

    [TestMethod]
    public void TestLoadRGB()
    {
        byte[] values = new byte[] { 0, 0, 255,   0, 255, 0, 255, 0, 0,   255, 255, 255 };
        Save(BitmapSource.Create(2, 2, 96, 96, PixelFormats.Bgr24, null, values, 6));

        IImage[] result = Parser.Load(path);

        Assert.AreEqual(4, result.Length);

        GraylevelImage red = (GraylevelImage)result[0];
        GraylevelImage green = (GraylevelImage)result[1];
        GraylevelImage blue = (GraylevelImage)result[2];
        RGBImage rgb = (RGBImage)result[3];

        Assert.AreEqual("The red channel", red.Name);
        Assert.AreEqual("The green channel", green.Name);
        Assert.AreEqual("The blue channel", blue.Name);
        Assert.AreEqual("The RGB image", result[3].Name);
        Assert.IsInstanceOfType(result[3], typeof(RGBImage));

        AssertValues(new int[,] { { 255, 0 }, { 0, 255 } }, red);
        AssertValues(new int[,] { { 0, 0 }, { 255, 255 } }, green);
        AssertValues(new int[,] { { 0, 255 }, { 0, 255 } }, blue);
    }

    #region helper methods

    private static void AssertValues(int[,] expected, GraylevelImage actual)
    {
        Assert.AreEqual(expected.GetLength(0), actual.Values.GetLength(0), "Width");
        Assert.AreEqual(expected.GetLength(1), actual.Values.GetLength(1), "Height");
        CollectionAssert.AreEqual(expected, actual.Values, "Channel: " + actual.Name);
    }

    private void Save(BitmapSource source)
    {
        TiffBitmapEncoder encoder = new TiffBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(source));

        using FileStream stream = File.Create(path);
        encoder.Save(stream);
    }

    private void PrintValuesArray(int[,] v)
    {
        for (int row = 0; row < v.GetLength(1); row++)
        {
            for (int col = 0; col < v.GetLength(0); col++)
            {
                Console.Write(v[col, row] + "\t");
            }
            Console.WriteLine();
        }
    }

    #endregion
}
