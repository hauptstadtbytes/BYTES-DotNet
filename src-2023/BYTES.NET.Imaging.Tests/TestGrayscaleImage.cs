using Microsoft.VisualStudio.TestTools.UnitTesting;
using BYTES.NET.Imaging;
using System;

namespace BYTES.NET.Imaging.Tests;

[TestClass]
public class TestGrayscaleImage
{

    GraylevelImage image;

    [TestInitialize]
    public void Init()
    {
        image = GraylevelImage.Sample8Bit();
    }


    [TestMethod]
    public void TestThreshold()
    {
        bool[,] expected = new bool[,]{
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, true  },
            { false, false, false, false, false, false, false, false, false, false, false, false, false, true,  true,  true  },
            { false, false, false, false, false, false, false, false, false, false, false, false, true,  true,  true,  true  },
            { false, false, false, false, false, false, false, false, false, false, false, true,  true,  true,  true,  true  },
            { false, false, false, false, false, false, false, false, false, false, true,  true,  true,  true,  true,  true  },
            { false, false, false, false, false, false, false, false, false, true,  true,  true,  true,  true,  true,  true  },
            { false, false, false, false, false, false, false, false, true,  true,  true,  true,  true,  true,  true,  true  },
            { false, false, false, false, false, false, false, false, true,  true,  true,  true,  true,  true,  true,  true  },
            { false, false, false, false, false, false, false, true,  true,  true,  true,  true,  true,  true,  true,  true  },
        };
        bool[,] result = GraylevelImage.Thresholding(image, 100);

        Assert.AreEqual(image.Width, result.GetLength(0));
        Assert.AreEqual(image.Height, result.GetLength(1));
    }
}
