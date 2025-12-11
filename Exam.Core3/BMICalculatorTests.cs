using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Core
{
    public class BMICalculatorTests
    {
        private BMICalculator _calculator;

        [SetUp]
        public void Setup()
        {
            _calculator = new BMICalculator();
        }
        //Câu 3
        [Test]
        public void Calculate_WhenHeightIsZero_ThrowsArgumentException()
        {
            double weight = 50;
            double height = 0;

            Assert.That(() => _calculator.Calculate(50, 0),
               Throws.TypeOf<ArgumentException>());
        }
    }
}
