using Microsoft.VisualStudio.TestTools.UnitTesting;
using CPW211_UnitTestStarterCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPW211_UnitTestStarterCode.Tests;

[TestClass()]
public class SimpleMathTests
{
    [TestMethod]
    [DataRow(5, 10)]
    [DataRow(0, 100)]
    [DataRow(-1, -10)]
    [DataRow(0, -0)]
    public void Add_TwoNumbers_ReturnsSum(double num1, double num2)
    {
        // Use the DataRow values to test the Add method
        double expected = num1 + num2;
        double actual = SimpleMath.Add(num1, num2);
        Assert.AreEqual(expected, actual, 1e-10);
    }

    [TestMethod]
    public void Multiply_TwoNumbers_ReturnsProduct()
    {
        // Use a few pairs of values to test the Multiply method
        Assert.AreEqual(20, SimpleMath.Multiply(4, 5));
        Assert.AreEqual(0, SimpleMath.Multiply(0, 1234));
        Assert.AreEqual(10, SimpleMath.Multiply(-2, -5));
        Assert.AreEqual(-6, SimpleMath.Multiply(2, -3));
    }

    [TestMethod]
    public void Divide_DenominatorZero_ThrowsArgumentException()
    {
        // Divide by zero should throw an argument exception with a message
        // "Denominator cannot be zero"
        var ex = Assert.ThrowsExactly<ArgumentException>(() => SimpleMath.Divide(5, 0));
        Assert.AreEqual("Denominator cannot be zero", ex.Message);
    }

    // TODO: Add a new test to test the Divide method with two valid numbers

    [TestMethod]
    public void Divide_TwoNumbers_ReturnsQuotient()
    {
        Assert.AreEqual(2, SimpleMath.Divide(10, 5));
        Assert.AreEqual(0.5, SimpleMath.Divide(1, 2));
        Assert.AreEqual(-3, SimpleMath.Divide(9, -3));
    }

    // TODO: Add a new test to test the subtract method with two valid numbers

    [TestMethod]
    public void Subtract_TwoNumbers_ReturnsDifference()
    {
        Assert.AreEqual(5, SimpleMath.Subtract(10, 5));
        Assert.AreEqual(-1, SimpleMath.Subtract(4, 5));
        Assert.AreEqual(0, SimpleMath.Subtract(3, 3));
    }
}