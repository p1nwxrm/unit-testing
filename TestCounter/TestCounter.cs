using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using kpz_lab12_unit_test;

namespace TestCounter
{
    [TestClass]
    public class TestCounter
    {
        [TestMethod]
        public void TestWithEmptyString()
        {
            string str = string.Empty;
            int expected = 0;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with empty string.");
        }

        [TestMethod]
        public void TestWithNumberAtBeginning()
        {
            string str = "12 студентів навчаються у групі, з них 5 склали іспит на 90 балів, а ще 3 отримали 75.";
            int expected = 5;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with number at the beginning of the string.");
        }

        [TestMethod]
        public void TestWithNumAtTheEnd()
        {
            string str = "У навчальній групі навчається 18 студентів, з яких 5 отримали оцінку 90, а ще 3 — 75 балів. " + 
                "На складі зберігається 4 ящики, у кожному з яких є 12 деталей і запасних елементів 6";
            int expected = 8;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with integer at the end of the string.");
        }

        [TestMethod]
        public void TestWithFloatNums1()
        {
            string str = "За період дослідження виконано 5 експериментів, середній показник склав 3,6, а граничне значення — 8,25. " +
                "У другому циклі було задіяно 2 процеси, 7 потоків та зафіксовано затримку 1,5 секунди після 12 перевірок.";
            int expected = 4;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with float numbers. DecimalSeparator - ','.");
        }

        [TestMethod]
        public void TestWithFloatNums2()
        {
            string str = "У першому звіті зафіксовано 3 помилки та 7 успішних перевірок, " +
                "середній коефіцієнт становив 2.75, а максимальне значення досягло 10.5. " +
                "Під час аналізу було оброблено 4 файли, використано 6 модулів і отримано результат 1.25 після 9 ітерацій.";
            int expected = 5;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with float numbers. DecimalSeparator - '.'.");
        }

        [TestMethod]
        public void TestWithNegativeNums()
        {
            string str = "Після перерахунку баланс змінився з - 20 до 15, при цьому попереднє значення становило - 8. " +
                "У таблиці результатів зазначено 6 коректних відповідей і - 4 помилки після 9 спроб.";
            int expected = 6;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with negative numbers.");
        }

        [TestMethod]
        public void TestWithNoNums()
        {
            string str = "Hello World!!!";
            int expected = 0;

            int actual = Counter.CountInt(str);
            Assert.AreEqual(expected, actual, "Error while testing with string that has no numbers.");
        }
    }
}
