using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UPG6;

namespace TaxiParkTests
{
    [TestClass]
    public class TaxiCarTests
    {
        [TestMethod]
        public void TaxiCar_Constructor_InitializesPropertiesCorrectly()
        {
            // Arrange & Act
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");

            // Assert
            Assert.AreEqual("Toyota", car.Brand);
            Assert.AreEqual("Camry", car.Model);
            Assert.AreEqual(2020, car.Year);
            Assert.AreEqual(50000, car.Mileage);
            Assert.AreEqual("Иванов Иван", car.Driver);
            Assert.AreEqual("в работе", car.Status);
        }

        [TestMethod]
        public void SetStatus_ValidStatus_ChangesStatus()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");

            // Act
            car.SetStatus("на ремонте");

            // Assert
            Assert.AreEqual("на ремонте", car.Status);
        }

        [TestMethod]
        public void SetStatus_InvalidStatus_DoesNotChangeStatus()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");
            string originalStatus = car.Status;

            // Act
            car.SetStatus("некорректный статус");

            // Assert
            Assert.AreEqual(originalStatus, car.Status);
        }

        [TestMethod]
        public void UpdateMileage_ValidNewMileage_UpdatesMileage()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");

            // Act
            car.UpdateMileage(60000);

            // Assert
            Assert.AreEqual(60000, car.Mileage);
        }

        [TestMethod]
        public void UpdateMileage_NewMileageLessThanCurrent_DoesNotUpdateMileage()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");
            int originalMileage = car.Mileage;

            // Act
            car.UpdateMileage(40000);

            // Assert
            Assert.AreEqual(originalMileage, car.Mileage);
        }

        [TestMethod]
        public void UpdateMileage_HighMileage_TriggersWarning()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");
            bool warningTriggered = false;

            // Перехватываем вывод консоли
            var originalOut = Console.Out;
            try
            {
                using (var writer = new StringWriter())
                {
                    Console.SetOut(writer);

                    // Act
                    car.UpdateMileage(210000);
                    var output = writer.ToString();

                    // Assert
                    Assert.IsTrue(output.Contains("Внимание!"));
                    Assert.IsTrue(output.Contains("Рекомендуется проверка!"));
                }
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }

        [TestMethod]
        public void IsHighMileage_MileageOver150000_ReturnsTrue()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 160000, "Иванов Иван");

            // Act
            bool result = car.IsHighMileage();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsHighMileage_MileageUnder150000_ReturnsFalse()
        {
            // Arrange
            var car = new TaxiCar("Toyota", "Camry", 2020, 140000, "Иванов Иван");

            // Act
            bool result = car.IsHighMileage();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsNewCar_CurrentYearMinus2_ReturnsTrue()
        {
            // Arrange
            int currentYear = DateTime.Now.Year;
            var car = new TaxiCar("Toyota", "Camry", currentYear - 2, 50000, "Иванов Иван");

            // Act
            bool result = car.IsNewCar();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsNewCar_CurrentYearMinus4_ReturnsFalse()
        {
            // Arrange
            int currentYear = DateTime.Now.Year;
            var car = new TaxiCar("Toyota", "Camry", currentYear - 4, 50000, "Иванов Иван");

            // Act
            bool result = car.IsNewCar();

            // Assert
            Assert.IsFalse(result);
        }
    }

    [TestClass]
    public class TaxiParkTests
    {
        private TaxiPark CreateTestPark()
        {
            var park = new TaxiPark();
            park.AddCar(new TaxiCar("Toyota", "Camry", 2020, 75000, "Иванов Андрей"));
            park.AddCar(new TaxiCar("Hyundai", "Solaris", 2021, 45000, "Петров Василий"));
            park.AddCar(new TaxiCar("Kia", "Rio", 2019, 90000, "Сидоров Михаил"));
            park.AddCar(new TaxiCar("Toyota", "Corolla", 2018, 160000, "Смирнов Дмитрий"));
            park.AddCar(new TaxiCar("Hyundai", "Creta", 2023, 15000, "Федорова Елена"));

            // Добавляем автомобиль на ремонт
            var repairCar = new TaxiCar("Lada", "Vesta", 2022, 30000, "Козлова Ольга");
            repairCar.SetStatus("на ремонте");
            park.AddCar(repairCar);

            return park;
        }

        [TestMethod]
        public void AddCar_AddsCarToPark()
        {
            // Arrange
            var park = new TaxiPark();
            var car = new TaxiCar("Toyota", "Camry", 2020, 50000, "Иванов Иван");

            // Act
            park.AddCar(car);
            int count = park.GetCarCount();

            // Assert
            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void RemoveCar_ExistingDriver_RemovesCar()
        {
            // Arrange
            var park = CreateTestPark();
            int initialCount = park.GetCarCount();

            // Act
            bool result = park.RemoveCar("Иванов Андрей");
            int finalCount = park.GetCarCount();

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(initialCount - 1, finalCount);
        }

        [TestMethod]
        public void RemoveCar_NonExistingDriver_ReturnsFalse()
        {
            // Arrange
            var park = CreateTestPark();
            int initialCount = park.GetCarCount();

            // Act
            bool result = park.RemoveCar("Несуществующий Водитель");
            int finalCount = park.GetCarCount();

            // Assert
            Assert.IsFalse(result);
            Assert.AreEqual(initialCount, finalCount);
        }

        [TestMethod]
        public void FindByDriver_ExistingDriver_ReturnsCar()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var car = park.FindByDriver("Иванов Андрей");

            // Assert
            Assert.IsNotNull(car);
            Assert.AreEqual("Иванов Андрей", car.Driver);
            Assert.AreEqual("Toyota", car.Brand);
        }

        [TestMethod]
        public void FindByDriver_NonExistingDriver_ReturnsNull()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var car = park.FindByDriver("Несуществующий Водитель");

            // Assert
            Assert.IsNull(car);
        }

        [TestMethod]
        public void FindByBrand_ExistingBrand_ReturnsCars()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var cars = park.FindByBrand("Toyota");

            // Assert
            Assert.AreEqual(2, cars.Count);
            Assert.IsTrue(cars.All(c => c.Brand == "Toyota"));
        }

        [TestMethod]
        public void FindByBrand_NonExistingBrand_ReturnsEmptyList()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var cars = park.FindByBrand("BMW");

            // Assert
            Assert.AreEqual(0, cars.Count);
        }

        [TestMethod]
        public void GetCarsByStatus_InWork_ReturnsCorrectCars()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var carsInWork = park.GetCarsByStatus("в работе");

            // Assert
            Assert.AreEqual(5, carsInWork.Count);
            Assert.IsTrue(carsInWork.All(c => c.Status == "в работе"));
        }

        [TestMethod]
        public void GetCarsByStatus_InRepair_ReturnsCorrectCars()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var carsInRepair = park.GetCarsByStatus("на ремонте");

            // Assert
            Assert.AreEqual(1, carsInRepair.Count);
            Assert.IsTrue(carsInRepair.All(c => c.Status == "на ремонте"));
        }

        [TestMethod]
        public void GetHighMileageCars_ReturnsCarsWithMileageOver150000()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var highMileageCars = park.GetHighMileageCars();

            // Assert
            Assert.AreEqual(1, highMileageCars.Count);
            Assert.IsTrue(highMileageCars.All(c => c.Mileage > 150000));
        }

        [TestMethod]
        public void GetNewCars_ReturnsCarsYoungerThan3Years()
        {
            // Arrange
            var park = CreateTestPark();
            int currentYear = DateTime.Now.Year;

            // Act
            var newCars = park.GetNewCars();

            // Assert
            Assert.IsTrue(newCars.Count > 0);
            Assert.IsTrue(newCars.All(c => c.Year >= currentYear - 3));
        }

        [TestMethod]
        public void GetCarCount_ReturnsCorrectCount()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            int count = park.GetCarCount();

            // Assert
            Assert.AreEqual(6, count);
        }

        [TestMethod]
        public void GetCarsInWorkCount_ReturnsCorrectCount()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            int count = park.GetCarsInWorkCount();

            // Assert
            Assert.AreEqual(5, count);
        }

        [TestMethod]
        public void GetCarsInRepairCount_ReturnsCorrectCount()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            int count = park.GetCarsInRepairCount();

            // Assert
            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void GetBrandStats_ReturnsCorrectStatistics()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var stats = park.GetBrandStats();

            // Assert
            Assert.AreEqual(4, stats.Count); // Toyota, Hyundai, Kia, Lada
            Assert.AreEqual(2, stats["Toyota"]);
            Assert.AreEqual(2, stats["Hyundai"]);
            Assert.AreEqual(1, stats["Kia"]);
            Assert.AreEqual(1, stats["Lada"]);
        }

        [TestMethod]
        public void GetAverageMileage_ReturnsCorrectAverage()
        {
            // Arrange
            var park = CreateTestPark();
            // 75000 + 45000 + 90000 + 160000 + 15000 + 30000 = 415000
            // 415000 / 6 = 69166.67

            // Act
            double average = park.GetAverageMileage();

            // Assert
            Assert.AreEqual(69166.67, average, 0.01);
        }

        [TestMethod]
        public void GetAverageMileage_EmptyPark_ReturnsZero()
        {
            // Arrange
            var park = new TaxiPark();

            // Act
            double average = park.GetAverageMileage();

            // Assert
            Assert.AreEqual(0, average);
        }

        [TestMethod]
        public void GetAverageAge_ReturnsCorrectAverage()
        {
            // Arrange
            var park = CreateTestPark();
            int currentYear = DateTime.Now.Year;

            // Act
            double averageAge = park.GetAverageAge();

            // Assert
            Assert.IsTrue(averageAge > 0);
        }

        [TestMethod]
        public void GetAverageAge_EmptyPark_ReturnsZero()
        {
            // Arrange
            var park = new TaxiPark();

            // Act
            double averageAge = park.GetAverageAge();

            // Assert
            Assert.AreEqual(0, averageAge);
        }

        [TestMethod]
        public void GetCarWithMaxMileage_ReturnsCarWithHighestMileage()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var car = park.GetCarWithMaxMileage();

            // Assert
            Assert.IsNotNull(car);
            Assert.AreEqual(160000, car.Mileage);
            Assert.AreEqual("Смирнов Дмитрий", car.Driver);
        }

        [TestMethod]
        public void GetCarWithMinMileage_ReturnsCarWithLowestMileage()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var car = park.GetCarWithMinMileage();

            // Assert
            Assert.IsNotNull(car);
            Assert.AreEqual(15000, car.Mileage);
            Assert.AreEqual("Федорова Елена", car.Driver);
        }

        [TestMethod]
        public void GetCarWithMaxMileage_EmptyPark_ReturnsNull()
        {
            // Arrange
            var park = new TaxiPark();

            // Act
            var car = park.GetCarWithMaxMileage();

            // Assert
            Assert.IsNull(car);
        }

        [TestMethod]
        public void GetCarWithMinMileage_EmptyPark_ReturnsNull()
        {
            // Arrange
            var park = new TaxiPark();

            // Act
            var car = park.GetCarWithMinMileage();

            // Assert
            Assert.IsNull(car);
        }

        [TestMethod]
        public void GetCarsInWork_ReturnsOnlyCarsInWorkStatus()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var carsInWork = park.GetCarsInWork();

            // Assert
            Assert.AreEqual(5, carsInWork.Count);
            Assert.IsTrue(carsInWork.All(c => c.Status == "в работе"));
        }

        [TestMethod]
        public void GetCarsInRepair_ReturnsOnlyCarsInRepairStatus()
        {
            // Arrange
            var park = CreateTestPark();

            // Act
            var carsInRepair = park.GetCarsInRepair();

            // Assert
            Assert.AreEqual(1, carsInRepair.Count);
            Assert.IsTrue(carsInRepair.All(c => c.Status == "на ремонте"));
        }
    }
}