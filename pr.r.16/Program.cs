using System;

namespace pr.r._16
{
    class Quarantine
    {
        private string inputDate;
        private double riskOfInfection;

        public string InputDate
        {
            get { return inputDate; }
            set { inputDate = value; }
        }

        public double RiskOfInfection
        {
            get { return riskOfInfection; }
            set { riskOfInfection = value; }
        }

        public Quarantine(string inputDate, double riskOfInfection)
        {
            InputDate = inputDate;
            RiskOfInfection = riskOfInfection;
        }
    }

    class Planet
    {
        private string title;
        private string type;
        private string status;
        private bool permissionToLand;
        private double mass;
        private double g;
        private double radius;
        private double p;
        private double levelRadiation;
        private double toxic;
        private double atmosphere;
        private double temperature;
        private Quarantine quarantineInfo;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        public bool PermissionToLand
        {
            get { return permissionToLand; }
            set { permissionToLand = value; }
        }

        public double Mass
        {
            get { return mass; }
            set { mass = value; }
        }

        public double G
        {
            get { return g; }
            set { g = value; }
        }

        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        public double P
        {
            get { return p; }
            set { p = value; }
        }

        public double LevelRadiation
        {
            get { return levelRadiation; }
            set { levelRadiation = value; }
        }

        public double Toxic
        {
            get { return toxic; }
            set { toxic = value; }
        }

        public double Atmosphere
        {
            get { return atmosphere; }
            set { atmosphere = value; }
        }

        public double Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

        public Quarantine QuarantineInfo
        {
            get { return quarantineInfo; }
            set { quarantineInfo = value; }
        }

        public Planet() { }

        public Planet(string title, string type, string status, bool permissionToLand,
                      double mass, double g, double radius, double p,
                      double levelRadiation, double toxic, double atmosphere,
                      double temperature, Quarantine quarantineInfo = null)
        {
            Title = title;
            Type = type;
            Status = status;
            PermissionToLand = permissionToLand;
            Mass = mass;
            G = g;
            Radius = radius;
            P = p;
            LevelRadiation = levelRadiation;
            Toxic = toxic;
            Atmosphere = atmosphere;
            Temperature = temperature;
            QuarantineInfo = quarantineInfo;
        }

        public void InputInfo(string title, string type, string status, bool permissionToLand,
                              double mass, double g, double radius, double p,
                              double levelRadiation, double toxic, double atmosphere,
                              double temperature, Quarantine quarantineInfo = null)
        {
            Title = title;
            Type = type;
            Status = status;
            PermissionToLand = permissionToLand;
            Mass = mass;
            G = g;
            Radius = radius;
            P = p;
            LevelRadiation = levelRadiation;
            Toxic = toxic;
            Atmosphere = atmosphere;
            Temperature = temperature;
            QuarantineInfo = quarantineInfo;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"\n----- Информация о планете: {Title} -----");
            Console.WriteLine($"Тип: {Type}");
            Console.WriteLine($"Статус: {Status}");

            if (QuarantineInfo != null)
            {
                Console.WriteLine($"Дата карантина: {QuarantineInfo.InputDate}");
                Console.WriteLine($"Риск заражения: {QuarantineInfo.RiskOfInfection}%");
            }

            if (PermissionToLand)
                Console.WriteLine("Разрешение на посадку: можно");
            else
                Console.WriteLine("Разрешение на посадку: нельзя");

            Console.WriteLine("----- Характеристики -----");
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
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("Попробуйте еще раз.\n");
        }

        static double ReadDouble(string prompt, bool allowNegative = false, bool allowZero = true)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    if (!double.TryParse(Console.ReadLine(), out double value))
                        throw new FormatException("Вы ввели некорректное числовое значение!");
                    if (!allowNegative && value < 0)
                        throw new Exception("Значение не может быть отрицательным!");
                    if (!allowZero && value == 0)
                        throw new Exception("Значение не может быть равно нулю!");
                    return value;
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }

        static int ReadIntRange(string prompt, int min, int max, string errorMessage)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    if (!int.TryParse(Console.ReadLine(), out int value) || value < min || value > max)
                        throw new FormatException(errorMessage);
                    return value;
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
            }
        }

        static void Main(string[] args)
        {
            Console.Title = "Практическая работа № 16.";
            bool repeat = true;

            while (repeat)
            {
                Console.BackgroundColor = ConsoleColor.Yellow;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.Clear();
                Console.WriteLine("Здравствуйте.");

                try
                {
                    string title;
                    while (true)
                    {
                        try
                        {
                            Console.Write("Введите название планеты: ");
                            title = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(title))
                                throw new Exception("Название планеты не может быть пустым!");
                            break;
                        }
                        catch (Exception ex)
                        {
                            HandleError(ex);
                        }
                    }

                    string type;
                    while (true)
                    {
                        try
                        {
                            Console.WriteLine("\nВыберите тип планеты:");
                            Console.WriteLine("1 - Землеподобная");
                            Console.WriteLine("2 - Газовая");
                            Console.WriteLine("3 - Ледяная");
                            Console.Write("Ваш выбор (1, 2 или 3): ");
                            string typeChoice = Console.ReadLine();
                            if (typeChoice == "1") { type = "Землеподобная"; break; }
                            else if (typeChoice == "2") { type = "Газовая"; break; }
                            else if (typeChoice == "3") { type = "Ледяная"; break; }
                            else throw new Exception("Неверный выбор типа планеты. Введите 1, 2 или 3!");
                        }
                        catch (Exception ex)
                        {
                            HandleError(ex);
                        }
                    }

                    string status;
                    Quarantine quarantineInfo = null;
                    while (true)
                    {
                        try
                        {
                            Console.WriteLine("\nПланета находится в карантине?");
                            Console.WriteLine("1 - Да");
                            Console.WriteLine("2 - Нет");
                            Console.Write("Ваш выбор (1 или 2): ");
                            string isQuarantine = Console.ReadLine();

                            if (isQuarantine == "1")
                            {
                                status = "На карантине";
                                int day = ReadIntRange("Введите день (1-31): ", 1, 31, "День должен быть числом от 1 до 31!");
                                int month = ReadIntRange("Введите месяц (1-12): ", 1, 12, "Месяц должен быть числом от 1 до 12!");
                                int year = ReadIntRange("Введите год: ", 0, int.MaxValue, "Год должен быть неотрицательным числом!");

                                double risk;
                                while (true)
                                {
                                    try
                                    {
                                        Console.Write("Введите риск заражения (от 0 до 100): ");
                                        if (!double.TryParse(Console.ReadLine(), out risk) || risk < 0 || risk > 100)
                                            throw new FormatException("Риск должен быть числом от 0 до 100!");
                                        break;
                                    }
                                    catch (FormatException fEx)
                                    {
                                        HandleError(fEx);
                                    }
                                    catch (Exception ex)
                                    {
                                        HandleError(ex);
                                    }
                                }

                                quarantineInfo = new Quarantine($"{day}.{month}.{year}", risk);
                                break;
                            }
                            else if (isQuarantine == "2")
                            {
                                while (true)
                                {
                                    try
                                    {
                                        Console.WriteLine("\nВыберите текущий статус:");
                                        Console.WriteLine("1 - Открыта");
                                        Console.WriteLine("2 - Закрыта");
                                        Console.Write("Ваш выбор (1 или 2): ");
                                        string statusChoice = Console.ReadLine();
                                        if (statusChoice == "1") { status = "Открыта"; break; }
                                        else if (statusChoice == "2") { status = "Закрыта"; break; }
                                        else throw new Exception("Неверный выбор статуса. Введите 1 или 2!");
                                    }
                                    catch (Exception ex)
                                    {
                                        HandleError(ex);
                                    }
                                }
                                break;
                            }
                            else
                            {
                                throw new Exception("Неверный выбор карантина. Введите 1 или 2!");
                            }
                        }
                        catch (Exception ex)
                        {
                            HandleError(ex);
                        }
                    }

                    bool permissionToLand;
                    while (true)
                    {
                        try
                        {
                            Console.WriteLine("\nРазрешение на посадку:");
                            Console.WriteLine("1 - Запрещено");
                            Console.WriteLine("2 - Разрешено");
                            Console.WriteLine("3 - Только беспилотные");
                            Console.Write("Ваш выбор (1, 2 или 3): ");
                            string landChoice = Console.ReadLine();
                            if (landChoice == "1") { permissionToLand = false; break; }
                            else if (landChoice == "2" || landChoice == "3") { permissionToLand = true; break; }
                            else throw new Exception("Неверный выбор разрешения. Введите 1, 2 или 3!");
                        }
                        catch (Exception ex)
                        {
                            HandleError(ex);
                        }
                    }

                    Console.WriteLine("\nВвод физических характеристик:");
                    double mass = ReadDouble("Масса: ", false, false);
                    double g = ReadDouble("Ускорение свободного падения: ", false, false);
                    double radius = ReadDouble("Радиус: ", false, false);
                    double temperature = ReadDouble("Средняя температура: ", true, true);
                    double p = ReadDouble("Давление: ", false, true);
                    double levelRadiation = ReadDouble("Уровень радиации: ", false, true);
                    double toxic = ReadDouble("Токсичность: ", false, true);
                    double atmosphere = ReadDouble("Атмосфера: ", false, true);

                    Planet myPlanet = new Planet(title, type, status, permissionToLand,
                                                 mass, g, radius, p, levelRadiation,
                                                 toxic, atmosphere, temperature, quarantineInfo);
                    myPlanet.PrintInfo();

                    Console.WriteLine("\nДемонстрация изменения данных через InputInfo:");
                    myPlanet.InputInfo("Земля", "Землеподобная", "Открыта", true,
                                       5.97, 9.81, 6371, 101.3, 0.1, 0, 78, 15, null);
                    myPlanet.PrintInfo();
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
                finally
                {
                    Console.ResetColor();
                    Console.BackgroundColor = ConsoleColor.Yellow;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Write("\nХотите выполнить программу еще раз? (1 - Да, любая другая клавиша - Выход): ");
                    if (Console.ReadLine() != "1")
                    {
                        repeat = false;
                        Console.WriteLine("Нажмите любую клавишу для выхода...");
                        Console.ReadKey();
                    }
                }
            }
        }
    }
}
3
