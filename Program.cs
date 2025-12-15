using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPG6
{
    public class TaxiCar
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        public string Status { get; set; }
        public string Driver { get; set; }

        public TaxiCar(string brand, string model, int year, int mileage, string driver)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Mileage = mileage;
            Driver = driver;
            Status = "в работе";
        }

        public void DisplayInfo()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Марка: {Brand}");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Год выпуска: {Year}");

            if (Mileage < 50000)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Пробег: {Mileage} км");
            }
            else if (Mileage < 150000)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Пробег: {Mileage} км");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Пробег: {Mileage} км");
            }
            Console.ResetColor();

            if (Status == "в работе")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Состояние: {Status}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Состояние: {Status}");
            }
            Console.ResetColor();
            Console.WriteLine($"Водитель: {Driver}");
            Console.WriteLine("----------------------------------------");
        }

        public void SetStatus(string newStatus)
        {
            if (newStatus == "в работе" || newStatus == "на ремонте")
            {
                Status = newStatus;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Статус изменен на: {newStatus}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Некорректный статус! Используйте 'в работе' или 'на ремонте'");
                Console.ResetColor();
            }
        }

        public void UpdateMileage(int newMileage)
        {
            if (newMileage >= Mileage)
            {
                Mileage = newMileage;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Пробег обновлен: {newMileage} км");
                Console.ResetColor();

                // Автоматическая проверка необходимости ремонта при большом пробеге
                if (Mileage > 200000 && Status == "в работе")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Внимание! Большой пробег ({Mileage} км). Рекомендуется проверка!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Новый пробег не может быть меньше текущего!");
                Console.ResetColor();
            }
        }

        public bool IsHighMileage()
        {
            return Mileage > 150000;
        }

        public bool IsNewCar()
        {
            return Year >= DateTime.Now.Year - 3;
        }
    }

    public class TaxiPark
    {
        private List<TaxiCar> cars;

        public TaxiPark()
        {
            cars = new List<TaxiCar>();
        }

        public void AddCar(TaxiCar car)
        {
            cars.Add(car);
        }

        public bool RemoveCar(string driver)
        {
            var car = FindByDriver(driver);
            if (car != null)
            {
                cars.Remove(car);
                return true;
            }
            return false;
        }

        public void DisplayAllCars()
        {
            if (cars.Count == 0)
            {
                Console.WriteLine("\nСписок автомобилей пуст!");
                return;
            }

            Console.WriteLine($"\nСПИСОК АВТОМОБИЛЕЙ ТАКСОПАРКА ({cars.Count} автомобилей)");

            for (int i = 0; i < cars.Count; i++)
            {
                Console.WriteLine($"\nАвтомобиль #{i + 1}");
                cars[i].DisplayInfo();
            }
        }

        public TaxiCar FindByDriver(string driverName)
        {
            return cars.FirstOrDefault(c => c.Driver.ToLower() == driverName.ToLower());
        }

        public List<TaxiCar> FindByBrand(string brand)
        {
            return cars.Where(c => c.Brand.ToLower() == brand.ToLower()).ToList();
        }

        public List<TaxiCar> GetCarsByStatus(string status)
        {
            return cars.Where(c => c.Status == status).ToList();
        }

        public List<TaxiCar> GetHighMileageCars()
        {
            return cars.Where(c => c.IsHighMileage()).ToList();
        }

        public List<TaxiCar> GetNewCars()
        {
            return cars.Where(c => c.IsNewCar()).ToList();
        }

        public List<TaxiCar> GetCarsInWork()
        {
            return cars.Where(c => c.Status == "в работе").ToList();
        }

        public List<TaxiCar> GetCarsInRepair()
        {
            return cars.Where(c => c.Status == "на ремонте").ToList();
        }

        public int GetCarCount()
        {
            return cars.Count;
        }

        public int GetCarsInWorkCount()
        {
            return cars.Count(c => c.Status == "в работе");
        }

        public int GetCarsInRepairCount()
        {
            return cars.Count(c => c.Status == "на ремонте");
        }

        public Dictionary<string, int> GetBrandStats()
        {
            return cars
                .GroupBy(c => c.Brand)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public double GetAverageMileage()
        {
            if (cars.Count == 0) return 0;
            return cars.Average(c => c.Mileage);
        }

        public double GetAverageAge()
        {
            if (cars.Count == 0) return 0;
            return cars.Average(c => DateTime.Now.Year - c.Year);
        }

        public TaxiCar GetCarWithMaxMileage()
        {
            return cars.OrderByDescending(c => c.Mileage).FirstOrDefault();
        }

        public TaxiCar GetCarWithMinMileage()
        {
            return cars.OrderBy(c => c.Mileage).FirstOrDefault();
        }
    }

    class Program
    {
        static void PrintHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("========================================================");
            Console.WriteLine("                 ТАКСОПАРК 'ГОРОДСКОЕ ТАКСИ'             ");
            Console.WriteLine("========================================================");
            Console.ResetColor();
        }

        static void PrintMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nГЛАВНОЕ МЕНЮ:");
            Console.ResetColor();
            Console.WriteLine("1.  Добавить новый автомобиль");
            Console.WriteLine("2.  Просмотреть все автомобили");
            Console.WriteLine("3.  Просмотреть автомобили в работе");
            Console.WriteLine("4.  Просмотреть автомобили на ремонте");
            Console.WriteLine("5.  Найти автомобиль по водителю");
            Console.WriteLine("6.  Найти автомобили по марке");
            Console.WriteLine("7.  Изменить статус автомобиля");
            Console.WriteLine("8.  Обновить пробег автомобиля");
            Console.WriteLine("9.  Показать автомобили с большим пробегом");
            Console.WriteLine("10. Показать новые автомобили");
            Console.WriteLine("11. Статистика таксопарка");
            Console.WriteLine("12. Удалить автомобиль");
            Console.WriteLine("13. Добавить тестовые данные");
            Console.WriteLine("0.  Выход");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nВыберите действие (0-13): ");
            Console.ResetColor();
        }

        static TaxiCar CreateCarFromInput()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nДОБАВЛЕНИЕ НОВОГО АВТОМОБИЛЯ");
            Console.ResetColor();

            Console.Write("Введите марку автомобиля: ");
            string brand = Console.ReadLine();

            Console.Write("Введите модель автомобиля: ");
            string model = Console.ReadLine();

            int year;
            while (true)
            {
                Console.Write("Введите год выпуска (2000-2024): ");
                if (int.TryParse(Console.ReadLine(), out year) && year >= 2000 && year <= DateTime.Now.Year)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Год должен быть от 2000 до {DateTime.Now.Year}!");
                Console.ResetColor();
            }

            int mileage;
            while (true)
            {
                Console.Write("Введите пробег (км): ");
                if (int.TryParse(Console.ReadLine(), out mileage) && mileage >= 0 && mileage <= 1000000)
                    break;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Пробег должен быть от 0 до 1 000 000 км!");
                Console.ResetColor();
            }

            Console.Write("Введите ФИО водителя: ");
            string driver = Console.ReadLine();

            return new TaxiCar(brand, model, year, mileage, driver);
        }

        static void SearchByDriver(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nПОИСК АВТОМОБИЛЯ ПО ВОДИТЕЛЮ");
            Console.ResetColor();

            Console.Write("Введите ФИО водителя для поиска: ");
            string driver = Console.ReadLine();

            var car = park.FindByDriver(driver);
            if (car != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nАвтомобиль найден:");
                Console.ResetColor();
                car.DisplayInfo();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nАвтомобиль с таким водителем не найден!");
                Console.ResetColor();
            }
        }

        static void SearchByBrand(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nПОИСК АВТОМОБИЛЕЙ ПО МАРКЕ");
            Console.ResetColor();

            Console.Write("Введите марку автомобиля для поиска: ");
            string brand = Console.ReadLine();

            var cars = park.FindByBrand(brand);
            if (cars.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nНайдено {cars.Count} автомобилей марки '{brand}':");
                Console.ResetColor();

                for (int i = 0; i < cars.Count; i++)
                {
                    Console.WriteLine($"\nАвтомобиль #{i + 1}");
                    cars[i].DisplayInfo();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nАвтомобили марки '{brand}' не найдены!");
                Console.ResetColor();
            }
        }

        static void ChangeCarStatus(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\nИЗМЕНЕНИЕ СТАТУСА АВТОМОБИЛЯ");
            Console.ResetColor();

            Console.Write("Введите ФИО водителя: ");
            string driver = Console.ReadLine();

            var car = park.FindByDriver(driver);
            if (car != null)
            {
                car.DisplayInfo();

                Console.WriteLine("\nВыберите новый статус:");
                Console.WriteLine("1. в работе");
                Console.WriteLine("2. на ремонте");
                Console.Write("Ваш выбор (1-2): ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        car.SetStatus("в работе");
                        break;
                    case "2":
                        car.SetStatus("на ремонте");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный выбор!");
                        Console.ResetColor();
                        break;
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nАвтомобиль с таким водителем не найден!");
                Console.ResetColor();
            }
        }

        static void UpdateCarMileage(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nОБНОВЛЕНИЕ ПРОБЕГА АВТОМОБИЛЯ");
            Console.ResetColor();

            Console.Write("Введите ФИО водителя: ");
            string driver = Console.ReadLine();

            var car = park.FindByDriver(driver);
            if (car != null)
            {
                Console.WriteLine($"\nТекущий пробег: {car.Mileage} км");

                int newMileage;
                while (true)
                {
                    Console.Write("Введите новый пробег (км): ");
                    if (int.TryParse(Console.ReadLine(), out newMileage) && newMileage >= 0)
                        break;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Введите корректный пробег!");
                    Console.ResetColor();
                }

                car.UpdateMileage(newMileage);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nАвтомобиль с таким водителем не найден!");
                Console.ResetColor();
            }
        }

        static void ShowHighMileageCars(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nАВТОМОБИЛИ С БОЛЬШИМ ПРОБЕГОМ (>150,000 км)");
            Console.ResetColor();

            var highMileageCars = park.GetHighMileageCars();
            if (highMileageCars.Count > 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nВнимание! {highMileageCars.Count} автомобилей с большим пробегом:");
                Console.ResetColor();

                for (int i = 0; i < highMileageCars.Count; i++)
                {
                    Console.WriteLine($"\nАвтомобиль #{i + 1}");
                    highMileageCars[i].DisplayInfo();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nНет автомобилей с большим пробегом!");
                Console.ResetColor();
            }
        }

        static void ShowNewCars(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nНОВЫЕ АВТОМОБИЛИ (моложе 3 лет)");
            Console.ResetColor();

            var newCars = park.GetNewCars();
            if (newCars.Count > 0)
            {
                Console.WriteLine($"\n{newCars.Count} новых автомобилей:");

                for (int i = 0; i < newCars.Count; i++)
                {
                    Console.WriteLine($"\nАвтомобиль #{i + 1}");
                    newCars[i].DisplayInfo();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nНет новых автомобилей!");
                Console.ResetColor();
            }
        }

        static void ShowParkStatistics(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nСТАТИСТИКА ТАКСОПАРКА");
            Console.ResetColor();

            int totalCars = park.GetCarCount();
            int carsInWork = park.GetCarsInWorkCount();
            int carsInRepair = park.GetCarsInRepairCount();
            double avgMileage = park.GetAverageMileage();
            double avgAge = park.GetAverageAge();
            var brandStats = park.GetBrandStats();
            var carWithMaxMileage = park.GetCarWithMaxMileage();
            var carWithMinMileage = park.GetCarWithMinMileage();

            Console.WriteLine($"Всего автомобилей: {totalCars}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Автомобилей в работе: {carsInWork}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Автомобилей на ремонте: {carsInRepair}");
            Console.ResetColor();
            Console.WriteLine($"Средний пробег: {avgMileage:F0} км");
            Console.WriteLine($"Средний возраст: {avgAge:F1} лет");

            if (brandStats.Count > 0)
            {
                Console.WriteLine($"\nРаспределение по маркам:");
                foreach (var stat in brandStats.OrderByDescending(s => s.Value))
                {
                    Console.WriteLine($"  {stat.Key}: {stat.Value} автомобилей");
                }
            }

            if (carWithMaxMileage != null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nАвтомобиль с максимальным пробегом:");
                Console.ResetColor();
                carWithMaxMileage.DisplayInfo();
            }

            if (carWithMinMileage != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nАвтомобиль с минимальным пробегом:");
                Console.ResetColor();
                carWithMinMileage.DisplayInfo();
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void RemoveCar(TaxiPark park)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nУДАЛЕНИЕ АВТОМОБИЛЯ ИЗ ТАКСОПАРКА");
            Console.ResetColor();

            Console.Write("Введите ФИО водителя для удаления: ");
            string driver = Console.ReadLine();

            var car = park.FindByDriver(driver);
            if (car != null)
            {
                car.DisplayInfo();
                Console.Write("\nВы уверены, что хотите удалить этот автомобиль? (да/нет): ");
                string confirm = Console.ReadLine().ToLower();

                if (confirm == "да" || confirm == "д" || confirm == "yes" || confirm == "y")
                {
                    if (park.RemoveCar(driver))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nАвтомобиль успешно удален!");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\nДействие отменено.");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nАвтомобиль с таким водителем не найден!");
                Console.ResetColor();
            }
        }

        static void AddTestData(TaxiPark park)
        {
            park.AddCar(new TaxiCar("Toyota", "Camry", 2020, 75000, "Иванов Андрей Сергеевич"));
            park.AddCar(new TaxiCar("Hyundai", "Solaris", 2021, 45000, "Петров Василий Иванович"));
            park.AddCar(new TaxiCar("Kia", "Rio", 2019, 90000, "Сидоров Михаил Петрович"));
            park.AddCar(new TaxiCar("Lada", "Vesta", 2022, 30000, "Козлова Ольга Леонидовна"));
            park.AddCar(new TaxiCar("Toyota", "Corolla", 2018, 120000, "Смирнов Дмитрий Владимирович"));
            park.AddCar(new TaxiCar("Hyundai", "Creta", 2023, 15000, "Федорова Елена Александровна"));
            park.AddCar(new TaxiCar("Kia", "Sportage", 2020, 85000, "Николаев Сергей Викторович"));
            park.AddCar(new TaxiCar("Lada", "Granta", 2021, 60000, "Морозова Ирина Анатольевна"));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nДобавлено 8 тестовых автомобилей!");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Console.Title = "Таксопарк 'Городское такси'";
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            TaxiPark park = new TaxiPark();

            // Добавляем тестовые данные при запуске
            AddTestData(park);

            while (true)
            {
                PrintHeader();
                PrintMenu();

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PrintHeader();
                        var newCar = CreateCarFromInput();
                        park.AddCar(newCar);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nАвтомобиль успешно добавлен в таксопарк!");
                        Console.ResetColor();
                        break;

                    case "2":
                        PrintHeader();
                        park.DisplayAllCars();
                        break;

                    case "3":
                        PrintHeader();
                        var carsInWork = park.GetCarsInWork();
                        if (carsInWork.Count > 0)
                        {
                            Console.WriteLine($"\nАВТОМОБИЛИ В РАБОТЕ ({carsInWork.Count} автомобилей)");
                            for (int i = 0; i < carsInWork.Count; i++)
                            {
                                Console.WriteLine($"\nАвтомобиль #{i + 1}");
                                carsInWork[i].DisplayInfo();
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nНет автомобилей в работе!");
                        }
                        break;

                    case "4":
                        PrintHeader();
                        var carsInRepair = park.GetCarsInRepair();
                        if (carsInRepair.Count > 0)
                        {
                            Console.WriteLine($"\nАВТОМОБИЛИ НА РЕМОНТЕ ({carsInRepair.Count} автомобилей)");
                            for (int i = 0; i < carsInRepair.Count; i++)
                            {
                                Console.WriteLine($"\nАвтомобиль #{i + 1}");
                                carsInRepair[i].DisplayInfo();
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nНет автомобилей на ремонте!");
                        }
                        break;

                    case "5":
                        PrintHeader();
                        SearchByDriver(park);
                        break;

                    case "6":
                        PrintHeader();
                        SearchByBrand(park);
                        break;

                    case "7":
                        PrintHeader();
                        ChangeCarStatus(park);
                        break;

                    case "8":
                        PrintHeader();
                        UpdateCarMileage(park);
                        break;

                    case "9":
                        PrintHeader();
                        ShowHighMileageCars(park);
                        break;

                    case "10":
                        PrintHeader();
                        ShowNewCars(park);
                        break;

                    case "11":
                        PrintHeader();
                        ShowParkStatistics(park);
                        break;

                    case "12":
                        PrintHeader();
                        RemoveCar(park);
                        break;

                    case "13":
                        PrintHeader();
                        AddTestData(park);
                        break;

                    case "0":
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine("\nДо свидания! Безопасных поездок!");
                        Console.ResetColor();
                        Console.WriteLine("Нажмите любую клавишу для выхода...");
                        Console.ReadKey();
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nНеверный выбор! Попробуйте снова.");
                        Console.ResetColor();
                        break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }
    }
}