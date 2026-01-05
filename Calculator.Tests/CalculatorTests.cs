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
        
        [Fact]
        public void Calculate_MultiplicationOfTwoNumbers_ReturnsCorrectResult()
        {
        // Arrange
        var calculator = new Calculator();

        // Act
        var result = calculator.Calculate("2*3");

        // Assert
        Assert.Equal(6, result);
        }

        [Fact]
        public void Calculate_SubtractionOfTwoNumbers_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            var result = calculator.Calculate("5-3");

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void Calculate_DivisionOfTwoNumbers_ReturnsCorrectResult()
        {
            // Arrange
            var calculator = new Calculator();

            // Act
            var result = calculator.Calculate("10/2");

            // Assert
            Assert.Equal(5, result);
        }

        [Fact]
        public void Calculate_AdditionWithSpaces_ReturnsCorrectResult()
        {
            var calculator = new Calculator();
            var result = calculator.Calculate(" 1 + 2 ");
            Assert.Equal(3, result);
        }

        [Fact]
        public void Calculate_DivisionByZero_ThrowsException()
        {
            var calculator = new Calculator();
            Assert.Throws<DivideByZeroException>(() => calculator.Calculate("8/0"));
        }

        [Fact]
        public void Calculate_OrderOfOperations_ReturnsCorrectResult()
        {
            var calculator = new Calculator();
            var result = calculator.Calculate("1+2*6");
            Assert.Equal(13, result);
        }



    }
}

