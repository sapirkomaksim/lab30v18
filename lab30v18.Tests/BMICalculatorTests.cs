using System;
using Xunit;
using lab30v18;

namespace lab30v18.Tests
{
    public class BMICalculatorTests
    {
        private readonly BMICalculator _calculator;

        public BMICalculatorTests()
        {
            // Arrange: Ініціалізуємо об'єкт перед кожним тестом
            _calculator = new BMICalculator();
        }

        // 1. Тест успішного розрахунку з [Fact]
        [Fact]
        public void Calculate_StandardInputs_ReturnsExpectedBmi()
        {
            // Act
            double result = _calculator.Calculate(70, 1.75);

            // Assert
            Assert.Equal(22.86, result);
        }

        // 2. Тест розрахунку з [Theory] (різні параметри)
        [Theory]
        [InlineData(50, 1.60, 19.53)]
        [InlineData(90, 1.80, 27.78)]
        [InlineData(100, 2.00, 25.0)]
        public void Calculate_MultipleInputs_ReturnsCorrectBmi(double weight, double height, double expected)
        {
            double result = _calculator.Calculate(weight, height);
            Assert.Equal(expected, result);
        }

        // 3. Edge case: Негативна або нульова вага має викидати помилку
        [Theory]
        [InlineData(0, 1.75)]
        [InlineData(-10, 1.75)]
        public void Calculate_InvalidWeight_ThrowsArgumentException(double weight, double height)
        {
            Assert.Throws<ArgumentException>(() => _calculator.Calculate(weight, height));
        }

        // 4. Edge case: Негативний або нульовий зріст має викидати помилку
        [Theory]
        [InlineData(70, 0)]
        [InlineData(70, -1.5)]
        public void Calculate_InvalidHeight_ThrowsArgumentException(double weight, double height)
        {
            Assert.Throws<ArgumentException>(() => _calculator.Calculate(weight, height));
        }

        // 5. Тест категорії "Underweight"
        [Fact]
        public void GetCategory_Bmi15_ReturnsUnderweight()
        {
            string category = _calculator.GetCategory(15.0);
            Assert.Equal("Underweight", category);
        }

        // 6. Тест категорії "Normal" (перевірка меж)
        [Theory]
        [InlineData(18.5)]
        [InlineData(22.0)]
        [InlineData(24.9)]
        public void GetCategory_NormalBmi_ReturnsNormal(double bmi)
        {
            string category = _calculator.GetCategory(bmi);
            Assert.Equal("Normal", category);
        }

        // 7. Тест категорії "Overweight" (перевірка меж)
        [Theory]
        [InlineData(25.0)]
        [InlineData(27.5)]
        [InlineData(29.9)]
        public void GetCategory_OverweightBmi_ReturnsOverweight(double bmi)
        {
            string category = _calculator.GetCategory(bmi);
            Assert.Equal("Overweight", category);
        }

        // 8. Тест категорії "Obese"
        [Theory]
        [InlineData(30.0)]
        [InlineData(35.5)]
        [InlineData(50.0)]
        public void GetCategory_ObeseBmi_ReturnsObese(double bmi)
        {
            string category = _calculator.GetCategory(bmi);
            Assert.Equal("Obese", category);
        }

        // 9. Edge case: Невалідний ІМТ для категорії
        [Theory]
        [InlineData(0)]
        [InlineData(-5.5)]
        public void GetCategory_InvalidBmi_ThrowsArgumentException(double bmi)
        {
            Assert.Throws<ArgumentException>(() => _calculator.GetCategory(bmi));
        }

        // 10. Інтеграційний тест (робота обох методів разом)
        [Fact]
        public void Integration_CalculateAndGetCategory_ReturnsCorrectResult()
        {
            // Людина вагою 65 кг і зростом 1.80 м має ІМТ 20.06 -> Normal
            double bmi = _calculator.Calculate(65, 1.80);
            string category = _calculator.GetCategory(bmi);

            Assert.Equal("Normal", category);
        }
    }
}