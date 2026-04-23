using Microsoft.VisualStudio.TestTools.UnitTesting;
using CityLibrary;

namespace CityLibrary.Tests
{
    [TestClass]
    public class CityDensityTests
    {

        [TestMethod]
        public void TestDensity_NormalCase()
        {
            // Площадь 100 км², население 50000 чел → плотность 500 чел/км²
            double result = CityDensityCalculator.CalculateDensity(100, 50000, 2);
            Assert.AreEqual(500.0, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_SmallCity()
        {
            // Площадь 10.5 км², население 10000 чел → плотность 952.38... чел/км²
            double result = CityDensityCalculator.CalculateDensity(10.5, 10000, 2);
            Assert.AreEqual(952.38, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_ZeroPopulation()
        {
            // Население 0 → плотность 0
            double result = CityDensityCalculator.CalculateDensity(50, 0, 2);
            Assert.AreEqual(0.0, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_HighPrecision()
        {
            // Проверка высокой точности
            double result = CityDensityCalculator.CalculateDensity(3, 10000, 4);
            Assert.AreEqual(3333.3333, result, 0.0001);
        }

        [TestMethod]
        public void TestDensity_ZeroArea()
        {
            // Площадь 0 → должно вернуть 0 (защита от деления на 0)
            double result = CityDensityCalculator.CalculateDensity(0, 50000, 2);
            Assert.AreEqual(0.0, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_NegativeArea()
        {
            // Отрицательная площадь → должно вернуть 0
            double result = CityDensityCalculator.CalculateDensity(-100, 50000, 2);
            Assert.AreEqual(0.0, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_NegativePopulation()
        {
            // Отрицательное население → должно вернуть 0
            double result = CityDensityCalculator.CalculateDensity(100, -5000, 2);
            Assert.AreEqual(0.0, result, 0.01);
        }

        [TestMethod]
        public void TestDensity_VerySmallArea()
        {
            // Очень маленькая площадь → очень высокая плотность
            double result = CityDensityCalculator.CalculateDensity(0.001, 1000, 2);
            Assert.AreEqual(1000000.0, result, 0.01);
        }
    }
}