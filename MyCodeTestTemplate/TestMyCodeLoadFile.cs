using Autodesk.Revit.DB;
using MyCode;
using System;
using Xunit;
using xUnitRevitUtils;

namespace MyCodeTestTemplate
{
    /// Класс тестирования MyCodeClass
    /// Реализует тесты для методов MyCodeClass
    /// Реализует IDisposable для очистки ресурсов после тестов
    public class TestMyCodeLoadFile : IDisposable
    {
        /// <summary>
        /// Путь к тестовой модели Revit
        /// </summary>
        private static String testModel = "Path//to//test_2023.rvt";
        /// <summary>
        /// Инстанс Document для тестовой модели Revit через xUnitRevitUtils
        /// </summary>
        private Document doc;

        /// <summary>
        /// Инициализация тестового класса
        /// </summary>
        public TestMyCodeLoadFile() {
            doc = xru.OpenDoc(testModel);
        }

        /// <summary>
        /// Тест для метода MyCodeMethod класса MyCodeClass
        /// </summary>
        [Fact]
        public void MyCodeClassMethodTest()
        {
            string myCodeField = MyCodeClass.MyCodeMethod(doc);
            Assert.Equal("ExpectedValue", myCodeField);
        }

        /// <summary>
        /// Очистка ресурсов после выполнения тестов
        /// </summary>
        public void Dispose()
        {
            doc.Dispose();
        }
    }
}
