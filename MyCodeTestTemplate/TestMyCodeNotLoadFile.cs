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
    public class TestMyCodeNotLoadFile
    {
        /// <summary>
        /// Путь к тестовой модели Revit
        /// </summary>
        
        /// <summary>
        /// Инстанс Document для тестовой модели Revit через xUnitRevitUtils
        /// </summary>
        private Document doc;

        /// <summary>
        /// Инициализация тестового класса
        /// </summary>
        public TestMyCodeNotLoadFile()
        {
            doc = xru.Uiapp.ActiveUIDocument.Document;
        }

        /// <summary>
        /// Тест для метода MyCodeMethod класса MyCodeClass
        /// </summary>
        [Fact]
        public void MyCodeClassMethodTest()
        {
            string myCodeField = MyCodeClass.MyCodeMethod(doc);
            String pi = doc.GetProjectId();
            Assert.Equal(pi, myCodeField);
        }
        
    }
}
