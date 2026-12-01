using MaxArrayApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MaxArrayApp.Tests;

[TestClass]
public class MaxFinderTests
{
    [TestMethod]
    public void FindMax_ArrayWithPositiveAndNegativeNumbers_ReturnsMaximum()
    {
        int[] numbers = { 12, -4, 27, 8, 3 };

        int? result = MaxFinder.FindMax(numbers);

        Assert.AreEqual(27, result);
    }

    [TestMethod]
    public void FindMax_ArrayWithOneElement_ReturnsThatElement()
    {
        int[] numbers = { -15 };

        int? result = MaxFinder.FindMax(numbers);

        Assert.AreEqual(-15, result);
    }

    [TestMethod]
    public void FindMax_EmptyArray_ReturnsNull()
    {
        int[] numbers = Array.Empty<int>();

        int? result = MaxFinder.FindMax(numbers);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void FindMax_NullArray_ReturnsNull()
    {
        int? result = MaxFinder.FindMax(null);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void FindMax_AllNegativeNumbers_ReturnsLargestNumber()
    {
        int[] numbers = { -9, -2, -17, -5 };

        int? result = MaxFinder.FindMax(numbers);

        Assert.AreEqual(-2, result);
    }
}
