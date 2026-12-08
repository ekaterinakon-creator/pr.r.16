//**********************************************************
//* Практическая работа #16                                *
//* Выполнил: Кондратюк Е.С., группа 2-ИСП                 *
//* Задание: Организация и использование функций           *
//**********************************************************
using System;
using System.Net.NetworkInformation;
namespace pr.r._16
{
    class Quarantine
    {
        public string InputDate;
        public double RiskOfInfection;
        public Quarantine(string inputDate, double riskOfInfection)
        {
            InputDate = inputDate;
            RiskOfInfection = riskOfInfection;
        }
    }
    class Planet
    {
        string title, type, status;
        double mass, g, radius, p, levelRadiation, toxic, atmosphere, temperature;
        bool permissionToLand;
        public Quarantine QuarantineInfo { get; set; }
        public double Temperature { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public bool PermissionToLand { get; set; }
        public double Mass { get; set; }
        public double G { get; set; }
        public double Radius { get; set; }
        public double P { get; set; }
        public double LevelRadiation { get; set; }
        public double Toxic { get; set; }
        public double Atmosphere { get; set; }
        public Planet() { }
        private void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ResetColor();
            Console.WriteLine("Попробуйте еще раз.\n");
        }
        private string GetDateString()
        {
            int day = 0, month = 0, year = 0;
            while (true)
            {
                try
                {
                    Console.Write("Введите день (1-31): ");
                    day = int.Parse(Console.ReadLine());
                    if (day < 1 || day > 31) throw new Exception("День должен быть от 1 до 31.");
                    break;
                }
                catch (Exception ex) { HandleError(ex); }
            }
            while (true)
            {
                try
                {
                    Console.Write("Введите месяц (1-12): ");
                    month = int.Parse(Console.ReadLine());
                    if (month < 1 || month > 12) throw new Exception("Месяц должен быть от 1 до 12.");
                    break;
                }
                catch (Exception ex) { HandleError(ex); }
            }
            while (true)
            {
                try
                {
                    Console.Write("Введите год: ");
                    year = int.Parse(Console.ReadLine());
                    if (year < 0) throw new Exception("Год не может быть отрицательным.");
                    break;
                }
                catch (Exception ex) { HandleError(ex); }
            }
            return $"{day}.{month}.{year}";
        }
        private double GetDoubleInput(string prompt, bool allowNegative = false, bool allowZero = true)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    double value = double.Parse(Console.ReadLine());
                    if (!allowNegative && value < 0)
                        throw new Exception("Значение не может быть отрицательным.");
                    if (!allowZero && value == 0)
                        throw new Exception("Значение не может быть равно нулю.");
                    return value;
                }
                catch (Exception ex) { HandleError(ex); }
            }
        }
        public void InputInfo()
        {
            while (true)
            {
                try
                {
                    Console.Write("Введите название планеты: ");
                    Title = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(Title))
                        throw new Exception("Название не может быть пустым.");
                    break;
                }
                catch (Exception ex) { HandleError(ex); }
            }
            Console.WriteLine($"\n--- Ввод данных для планеты: {Title} ---");
            while (true)
            {
                try
                {
                    Console.WriteLine("Выберите тип планеты:");
                    Console.WriteLine("1 - Землеподобная");
                    Console.WriteLine("2 - Газовая");
                    Console.WriteLine("3 - Ледяная");
                    Console.Write("Ваш выбор (1, 2 или 3): ");
                    string typeChoice = Console.ReadLine();
                    if (typeChoice == "1") { Type = "Землеподобная"; break; }
                    else if (typeChoice == "2") { Type = "Газовая"; break; }
                    else if (typeChoice == "3") { Type = "Ледяная"; break; }
                    else throw new Exception("Неверный выбор. Введите 1, 2 или 3.");
                }
                catch (Exception ex) { HandleError(ex); }
            }
            while (true)
            {
                try
                {
                    Console.WriteLine("Планета находится в карантине?");
                    Console.WriteLine("1 - Да");
                    Console.WriteLine("2 - Нет");
                    Console.Write("Ваш выбор (1 или 2): ");
                    string isQuarantine = Console.ReadLine();
                    if (isQuarantine == "1")
                    {
                        Status = "На карантине";
                        string date = GetDateString();
                        double risk = 0;
                        while (true)
                        {
                            try
                            {
                                Console.Write("Введите риск заражения (от 0 до 100): ");
                                risk = double.Parse(Console.ReadLine());
                                if (risk < 0 || risk > 100)
                                    throw new Exception("Риск должен быть в диапазоне от 0 до 100.");
                                break;
                            }
                            catch (Exception ex) { HandleError(ex); }
                        }
                        QuarantineInfo = new Quarantine(date, risk);
                        break;
                    }
                    else if (isQuarantine == "2")
                    {
                        while (true)
                        {
                            try
                            {
                                Console.WriteLine("Выберите текущий статус:");
                                Console.WriteLine("1 - Открыта");
                                Console.WriteLine("2 - Закрыта");
                                Console.Write("Ваш выбор (1 или 2): ");
                                string statusChoice = Console.ReadLine();
                                if (statusChoice == "1") { Status = "Открыта"; break; }
                                else if (statusChoice == "2") { Status = "Закрыта"; break; }
                                else throw new Exception("Неверный выбор. Введите 1 или 2.");
                            }
                            catch (Exception ex) { HandleError(ex); }
                        }
                        break;
                    }
                    else
                    {
                        throw new Exception("Неверный выбор. Введите 1 или 2.");
                    }
                }
                catch (Exception ex) { HandleError(ex); }
            }
            while (true)
            {
                try
                {
                    Console.WriteLine("Разрешение на посадку:");
                    Console.WriteLine("1 - Запрещено");
                    Console.WriteLine("2 - Разрешено");
                    Console.WriteLine("3 - Только беспилотные");
                    Console.Write("Ваш выбор (1, 2 или 3): ");

                    string landChoice = Console.ReadLine();

                    if (landChoice == "1") { PermissionToLand = false; break; }
                    else if (landChoice == "2" || landChoice == "3") { PermissionToLand = true; break; }
                    else throw new Exception("Неверный выбор. Введите 1, 2 или 3.");
                }
                catch (Exception ex) { HandleError(ex); }
            }
            Console.WriteLine("Ввод физических характеристик");
            Mass = GetDoubleInput("Масса: ", false, false);
            G = GetDoubleInput("Ускорение свободного падения: ", false, false);
            Radius = GetDoubleInput("Радиус: ", false, false);
            Temperature = GetDoubleInput("Средняя температура: ", true);
            P = GetDoubleInput("Давление: ", false);
            LevelRadiation = GetDoubleInput("Уровень радиации: ", false);
            Toxic = GetDoubleInput("Токсичность: ", false);
            Atmosphere = GetDoubleInput("Атмосфера: ", false);
        }
        public void PrintInfo()
        {
            Console.WriteLine($"\n-----ИНФОРМАЦИЯ О ПЛАНЕТЕ: {Title}-----");
            Console.WriteLine($"Тип: {Type}");
            Console.WriteLine($"Статус: {Status}");
            if (QuarantineInfo != null)
            {
                Console.WriteLine($"Дата карантина: {QuarantineInfo.InputDate}");
                Console.WriteLine($"Риск заражения: {QuarantineInfo.RiskOfInfection}%");
            }
            if (PermissionToLand)
                Console.WriteLine("Разрешение на посадку: МОЖНО");
            else
                Console.WriteLine("Разрешение на посадку: НЕЛЬЗЯ");
            Console.WriteLine($"\n-----ХАРАКТЕРИСТИКИ-----");
            Console.WriteLine($"Масса: {Mass}");
            Console.WriteLine($"Ускорение свободного падения: {G}");
            Console.WriteLine($"Радиус: {Radius}");
            Console.WriteLine($"Средняя температура: {Temperature}");
            Console.WriteLine($"Давление: {P}");
            Console.WriteLine($"Уровень радиации: {LevelRadiation}");
            Console.WriteLine($"Токсичность: {Toxic}");
            Console.WriteLine($"Атмосфера: {Atmosphere}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Planet myPlanet = new Planet();
            myPlanet.InputInfo();
            myPlanet.PrintInfo();
            Console.ReadKey();
        }
    }
}