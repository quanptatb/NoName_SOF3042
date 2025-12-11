using NUnit.Framework;
using Test2;
using System;

namespace Exam.Tests
{
    [TestFixture]
    public class BMICalculatorTests
    {
        [Test]
        public void CalculateBMI_BasicTest()
        {
            var calculator = new BMICalculator();

            double result = calculator.Calculate(70, 1.75);

            TestContext.Out.WriteLine("BMI = " + result);

            Assert.AreEqual(22.9, result);
        }
        public class BMICalculator
        {
            public double Calculate(double weight, double height)
            {
                return Math.Round(weight / (height * height), 1);
            }
        }
    }
}
