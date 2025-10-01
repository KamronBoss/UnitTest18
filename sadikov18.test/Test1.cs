using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace sadikov18.Test
{
    [TestClass]
    public class Test1
    {
        // Проверка  F = -ax^2 - b (x < 5 и c != 0)
        [DataTestMethod]
        [DataRow(2, 3, 1, 2, -11)]    
        [DataRow(1, -5, 2, 4, -11)]   
        [DataRow(0, 3, -7, 1, -3)]    
        public void Case_xLessThan5_cNotZero(double a, double b, double c, double x, double expected)
        {
            double actual = sadikov18.Variant7.Calculate(a, b, c, x);

            Assert.AreEqual(expected, actual, 1e-6, "Неверный результат при x < 5 и c != 0");
            Assert.IsTrue(actual <= 0, "Значение должно быть неположительным в этой ветке");
        }

        // Проверка  F = (x - a)/x (x > 5 и c = 0)
        [DataTestMethod]
        [DataRow(2, 3, 0, 6, 0.6666667)]
        [DataRow(-4, 1, 0, 10, 1.4)]
        [DataRow(0, 5, 0, 8, 1)]
        public void Case_xGreaterThan5_cZero(double a, double b, double c, double x, double expected)
        {
            double actual = sadikov18.Variant7.Calculate(a, b, c, x);

            Assert.AreEqual(expected, actual, 1e-6, "Неверный результат при x > 5 и c = 0");
            Assert.AreNotEqual(double.NaN, actual, "Результат не должен быть NaN");
        }

        //Проверка  F = -x/c (остальные случаи)
        [DataTestMethod]
        [DataRow(2, 3, 4, 5, -1.25)]
        [DataRow(1, 1, -2, 5, 2.5)]
        [DataRow(0, 0, 10, 0, 0)]
        public void Case_Default(double a, double b, double c, double x, double expected)
        {
            double actual = sadikov18.Variant7.Calculate(a, b, c, x);

            Assert.AreEqual(expected, actual, 1e-6, "Неверный результат в общем случае");
            Assert.IsFalse(double.IsInfinity(actual), "Результат не должен быть бесконечным");
        }

        //Исключение: деление на ноль (-x/c,  c=0)
        [TestMethod]
        public void Case_Exception_cZero()
        {
            Assert.ThrowsException<DivideByZeroException>(() =>
            {
                sadikov18.Variant7.Calculate(1, 2, 0, 5);
            });
        }

        //Исключение: деление на ноль ( (x-a)/x,  x=0)
        [TestMethod]
        public void Case_Exception_xZeroInSecondFormula()
        {
            Assert.ThrowsException<DivideByZeroException>(() =>
            {
                sadikov18.Variant7.Calculate(1, 2, 0, 0);
            });
        }

        //исключение при делении на ноль (c == 0 в других условиях)
        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Case_Exception_cZeroInOtherFormula()
        {
    
            int a = 2, b = 3, c = 0, x = 5;

         
            Variant7.Calculate(a, b, c, x);
        }
    }
}
