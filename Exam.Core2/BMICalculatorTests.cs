using NUnit.Framework;
using Exam.Core2;

namespace Exam.Core2
{
    public class BMICalculator
    {
        private Unittest bmi;

        [SetUp]
        public void Setup()
        {
            bmi = new Unittest();
        }

        // Kiểm tra GetCategory với dữ liệu đa dạng (Data Driven Test)
        [TestCase(17.0, "Underweight")]  // Nhẹ cân
        [TestCase(18.4, "Underweight")]  // Cận biên dưới

        [TestCase(18.5, "Normal")]       // Biên 18.5
        [TestCase(24.9, "Normal")]       // Cận biên trên

        [TestCase(25.0, "Overweight")]   // Biên 25
        [TestCase(29.9, "Overweight")]   // Cận biên trên

        [TestCase(30.0, "Obese")]        // Biên 30
        [TestCase(35.0, "Obese")]        // Béo phì

        [Test]
        public void Test_GetCategory(double bmiValue, string expected)
        {
            string result = bmi.GetCategory(bmiValue);
            Assert.That(result, Is.EqualTo(expected));

            if (expected != result)
            {
                throw new AssertionException($"Expected category for BMI {bmiValue} is {expected}, but got {result}");
            }
        }
    }
}
