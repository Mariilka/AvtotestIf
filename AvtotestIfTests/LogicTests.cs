using Microsoft.VisualStudio.TestTools.UnitTesting;
using First;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First.Tests
{
    [TestClass()]
    public class LogicTests
    {
        [TestMethod()]
        public void FindMaxDigitTestFirst()
        {
            int number = 321;
            int expected = 3;

            int result = Logic.FindMaxDigit(number);

            Assert.AreEqual(expected, result); // сравниваем
        }
        public void FindMaxDigitTestSecond()
        {
            int number = 361;
            int expected = 6;

            int result = Logic.FindMaxDigit(number);

            Assert.AreEqual(expected, result); // сравниваем
        }
        public void FindMaxDigitTestThree()
        {
            int number = 369;
            int expected = 9;

            int result = Logic.FindMaxDigit(number);

            Assert.AreEqual(expected, result); // сравниваем
        }
    }
}