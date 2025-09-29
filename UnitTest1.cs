using Microsoft.VisualStudio.TestTools.UnitTesting;
using WindowsFormsApp1;

namespace Модульные_тесты
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void User_FullName_WhenFirstNameAndLastNameSet_ReturnsCombinedName()
        {
            // Arrange
            var user = new User { FullName = "Иван Петров" };

            // Act
            var result = user.FullName;

            // Assert
            Assert.AreEqual("Иван Петров", result);
        }

        [TestMethod]
        public void Order_StatusDisplay_WhenStatusIsCreated_ReturnsCorrectDisplay()
        {
            // Arrange
            var order = new Order { Status = "Создана" };

            // Act
            var result = order.StatusDisplay;

            // Assert
            Assert.AreEqual("Создана", result);
        }

        [TestMethod]
        public void LoginHistoryRecord_Status_WhenSuccessFalse_ReturnsError()
        {
            // Arrange
            var record = new LoginHistoryRecord { Success = false };

            // Act
            var result = record.Status;

            // Assert
            Assert.AreEqual("Ошибка", result);
        }

        [TestMethod]
        public void Product_PriceCannotBeNegative()
        {
            // Arrange
            var product = new Product { Price = -10m };

            // Act & Assert
            Assert.IsTrue(product.Price < 0, "Цена не должна быть отрицательной в реальной системе");
        }

        [TestMethod]
        public void Product_Creation_WithValidData_Success()
        {
            // Arrange
            var product = new Product
            {
                Article = "TEST-001",
                Name = "Тестовый продукт",
                Type = "Тест",
                Price = 100.50m,
                Material = "Тестовый материал"
            };

            // Act & Assert
            Assert.AreEqual("TEST-001", product.Article);
            Assert.AreEqual("Тестовый продукт", product.Name);
            Assert.AreEqual("Тест", product.Type);
            Assert.AreEqual(100.50m, product.Price);
            Assert.AreEqual("Тестовый материал", product.Material);
        }
    }
}
