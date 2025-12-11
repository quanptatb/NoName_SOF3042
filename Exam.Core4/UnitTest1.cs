using NUnit.Framework;
using Exam.Core;

namespace Exam.Test
{
    [TestFixture]
    public class BMICalculatorTests
    {
        private BMICalculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new BMICalculator();
        }

        [TestCase(17.0, ExpectedResult = "Underweight")]

        // Test case 2: Ngay tại biên 18.4 (Vẫn là Underweight)
        [TestCase(18.4, ExpectedResult = "Underweight")]

        // Test case 3: Bình thường (18.5 <= bmi < 25)
        [TestCase(18.5, ExpectedResult = "Normal")]
        [TestCase(22.0, ExpectedResult = "Normal")]
        [TestCase(24.9, ExpectedResult = "Normal")]

        // Test case 4: Thừa cân (25 <= bmi < 30)
        [TestCase(25.0, ExpectedResult = "Overweight")]
        [TestCase(29.9, ExpectedResult = "Overweight")]

        // Test case 5: Béo phì (>= 30)
        [TestCase(30.0, ExpectedResult = "Obese")]
        [TestCase(35.5, ExpectedResult = "Obese")]

        public string TestGetCategory_UsingExpectedResult(double bmiInput)
        {
            return _calculator.GetCategory(bmiInput);
        }
    }
}