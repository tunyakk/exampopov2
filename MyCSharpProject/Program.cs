using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace MathAndStringTests
{
    // КЛАССЫ ДЛЯ РЕАЛИЗАЦИИ ФУНКЦИОНАЛЬНОСТИ

    /// Класс для базовых математических операций
    public class MathOperations
    {
        public int Add(int a, int b) => a + b;

        public int Subtract(int a, int b) => a - b;

        public int Multiply(int a, int b) => a * b;

        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль невозможно");
            return a / b;
        }

        public int Modulo(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль невозможно");
            return a % b;
        }

        public double Power(double baseNumber, double exponent) => Math.Pow(baseNumber, exponent);

        public double SquareRoot(double number)
        {
            if (number < 0)
                throw new ArgumentException("Нельзя извлечь корень из отрицательного числа");
            return Math.Sqrt(number);
        }

        public int AbsoluteValue(int number) => Math.Abs(number);

        public int AbsoluteValueNegative(int number) => Math.Abs(number);

        public double Round(double number) => Math.Round(number);
    
[Fact]
        public void Test09_AbsoluteValueNegative()
        {
            // Arrange
            int number = -100;
            int expected = 100;

            // Act
            int result = _mathOps.AbsoluteValueNegative(number);

            // Assert
            Assert.Equal(expected, result);
            Assert.True(result > 0); // Дополнительная проверка, что результат положительный
        }
    }
}
