using System;

namespace lab30v18
{
    public class BMICalculator
    {
        // Метод для розрахунку ІМТ (BMI). Формула: вага / (зріст * зріст)
        public double Calculate(double weightKg, double heightM)
        {
            if (weightKg <= 0)
                throw new ArgumentException("Вага має бути більшою за нуль.", nameof(weightKg));

            if (heightM <= 0)
                throw new ArgumentException("Зріст має бути більшим за нуль.", nameof(heightM));

            double bmi = weightKg / (heightM * heightM);
            return Math.Round(bmi, 2); // Округлюємо до 2 знаків після коми
        }

        // Метод для отримання категорії за значенням ІМТ
        public string GetCategory(double bmi)
        {
            if (bmi <= 0)
                throw new ArgumentException("ІМТ має бути більшим за нуль.", nameof(bmi));

            if (bmi < 18.5) return "Underweight";
            if (bmi <= 24.9) return "Normal";
            if (bmi <= 29.9) return "Overweight";

            return "Obese";
        }
    }
}