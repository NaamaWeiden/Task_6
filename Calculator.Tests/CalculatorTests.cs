using Xunit;
using Calculator;

namespace Calculator.Tests
{
    public class CalculatorTests
    {
        [Fact]
        public void Calculate_AdditionOfTwoNumbers_ReturnsCorrectResult()
        {
            var calculator = new Calculator();

            var result = calculator.Calculate("1+2");

            Assert.Equal(3, result);
        }
    }
}
