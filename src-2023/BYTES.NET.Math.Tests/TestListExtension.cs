using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using BYTES.NET.Math;

namespace BYTES.NET.Math.Tests;

[TestClass]
public class TestListExtension
{
    List<string> lst;

    [TestInitialize]
    public void Init()
    {
        lst = ["a", "bb", "bb", "ccc", "ccc", "ccc", "dddd", "", "bb"];
    }

    [TestMethod]
    public void TestAggregated()
    {
        Dictionary<string, int>  agg = lst.Aggregated();

        Dictionary<string, int> expected = new Dictionary<string, int>
        {
            ["a"] = 1,
            ["bb"] = 3,
            ["ccc"] = 3,
            ["dddd"] = 1,
            [""] = 1
        };

        CollectionAssert.AreEquivalent(agg, expected);
    }
}
