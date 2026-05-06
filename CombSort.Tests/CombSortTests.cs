using Microsoft.VisualStudio.TestTools.UnitTesting;
using CombSort.API.Services;

namespace CombSort.Tests;

[TestClass]
public class CombSortTests
{
    [TestMethod]
    public void CombSort_ShouldSortRandomArray()
    {
        // Arrange
        int[] input = { 8, 4, 1, 9, 3 };

        // Act
        var result = SortService.CombSort(input);

        // Assert
        CollectionAssert.AreEqual(
            new int[] { 1, 3, 4, 8, 9 },
            result);
    }

    [TestMethod]
    public void CombSort_ShouldSortEmptyArray()
    {
        // Arrange
        int[] input = [];

        // Act
        var result = SortService.CombSort(input);

        // Assert
        Assert.AreEqual(0, result.Length);
    }

    [TestMethod]
    public void CombSort_ShouldSortSingleElement()
    {
        // Arrange
        int[] input = { 5 };

        // Act
        var result = SortService.CombSort(input);

        // Assert
        CollectionAssert.AreEqual(
            new int[] { 5 },
            result);
    }

    [TestMethod]
    public void CombSort_ShouldSortAlreadySortedArray()
    {
        // Arrange
        int[] input = { 1, 2, 3, 4, 5 };

        // Act
        var result = SortService.CombSort(input);

        // Assert
        CollectionAssert.AreEqual(
            new int[] { 1, 2, 3, 4, 5 },
            result);
    }

    [TestMethod]
    public void CombSort_ShouldSortReverseArray()
    {
        // Arrange
        int[] input = { 5, 4, 3, 2, 1 };

        // Act
        var result = SortService.CombSort(input);

        // Assert
        CollectionAssert.AreEqual(
            new int[] { 1, 2, 3, 4, 5 },
            result);
    }
}