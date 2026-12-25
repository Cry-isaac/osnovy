using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    const string DATA_FOLDER = "data";
    const string REPORTS_FOLDER = "reports";
    const string TARIFFS_FILE = "tariffs.txt";
    const string SHIPMENTS_FILE = "shipments.csv";
    const string JOURNAL_FILE = "journal.csv";
    const string ERRORS_FILE = "errors.log";

    static readonly string baseDir = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string dataDir = Path.Combine(baseDir, DATA_FOLDER);
    static readonly string reportsDir = @"D:\Programs\Programing\Univer\C#\practikum\Main\3lab\reports";
    static readonly CultureInfo invariant = CultureInfo.InvariantCulture;

    static TariffSettings settings = new TariffSettings();
    static string lastReportText = "";

    static double CheckNumber(string a, string error_max, string error_min, double min, double max = -1)
    {
        double number = 0;
        bool isNumber = false;
        while (!isNumber)
        {
            Console.Write(a);
            isNumber = double.TryParse(Console.ReadLine(), out number);
            if (!isNumber)
            {
                Console.WriteLine("Ошибка: неверный ввод! Необходимо число!");
            }
            else if (max != -1 && number >= max)
            {
                Console.WriteLine(error_max);
                isNumber = false;
            }
            else if (max == -1 && number < min || max != -1 && number <= min)
            {
                Console.WriteLine(error_min);
                isNumber = false;
            }
        }

        return number;
    }

    static bool CheckBool(string a)
    {
        char answerPlayer;
        Console.Write(a);
        while (!char.TryParse(Console.ReadLine(), out answerPlayer) || answerPlayer != 'д' && answerPlayer != 'н')
        {
            Console.WriteLine("\nОшибка: Введите д/н\n");
            Console.Write(a);
        }

        return answerPlayer == 'д';
    }

    static void Parameters(out double weight, out double volume, out double distance)
    {
        const double WEIGHT_MIN = 0, WEIGHT_MAX = 20_000;
        const double VOLUME_MIN = 0, VOLUME_MAX = 90;
        const double DISTANCE_MIN = 0, DISTANCE_MAX = 10_000;

        const string ERROR_MAX = "Ошибка: {0} свыше {1} {2} — требуется спецтранспорт, расчёт невозможен. Повторите ввод.";
        const string ERROR_MIN = "Ошибка: {0} ниже предела, расчёт невозможен. Повторите ввод.";

        string weightMaxError = string.Format(ERROR_MAX, "масса", WEIGHT_MAX, "кг");
        string volumeMaxError = string.Format(ERROR_MAX, "объем", VOLUME_MAX, "м3");
        string distanceMaxError = string.Format(ERROR_MAX, "расстояние", DISTANCE_MAX, "км");

        string weightMinError = string.Format(ERROR_MIN, "масса");
        string volumeMinError = string.Format(ERROR_MIN, "объем");
        string distanceMinError = string.Format(ERROR_MIN, "расстояние");

        const string WEIGHT = "Масса груза (кг): ";
        const string VOLUME = "Объём груза (м3): ";
        const string DISTANCE = "Расстояние перевозки (км): ";

        weight = CheckNumber(WEIGHT, weightMaxError, weightMinError, WEIGHT_MIN, WEIGHT_MAX);
        volume = CheckNumber(VOLUME, volumeMaxError, volumeMinError, VOLUME_MIN, VOLUME_MAX);
        distance = CheckNumber(DISTANCE, distanceMaxError, distanceMinError, DISTANCE_MIN, DISTANCE_MAX);

        Console.WriteLine("Данные сохранены.\n");
    }

    static void SelectingAPlan(out double rate, out string rateName)
    {
        var RATES = new Dictionary<int, (string Name, double Coef)>
        {
            { 1, ("эконом", settings.EconomyMultiplier) },
            { 2, ("стандарт", 1.0) },
            { 3, ("экспресс", settings.ExpressMultiplier) }
        };

        Console.Write("Тариф (1 - эконом, 2 - стандарт, 3 - экспресс): ");

        byte choicePlayer = 2;

        while (!byte.TryParse(Console.ReadLine(), out choicePlayer) || !RATES.ContainsKey(choicePlayer))
        {
            Console.Write("Введите корректное значение!\nТариф (1 - эконом, 2 - стандарт, 3 - экспресс): ");
        }

        rate = RATES[choicePlayer].Coef;
        rateName = RATES[choicePlayer].Name;
        Console.WriteLine($"Выбран тариф «{rateName}», множитель {F(rate)}.\n");
    }

    static void ConfigureAllowances(out bool fragile, out bool insurance, out double price)
    {
        const double PRICE_MIN = 0;
        const string PRICE = "Объявленная стоимость груза (руб.): ";
        const string ERROR_MIN = "Ошибка: {0} ниже предела, расчёт невозможен. Повторите ввод.";

        fragile = CheckBool("Хрупкий груз? (д/н):");
        insurance = CheckBool("Страховать груз? (д/н):");

        price = CheckNumber(PRICE, "", ERROR_MIN, PRICE_MIN);
        Console.WriteLine("Надбавки сохранены.\n");
    }

    static void Calculation(string rateName, double rate, bool fragile, bool insurance, double price, double weight, double volume, double distance)
    {
        const int SHIFT = 35;

        string zoneRange;
        double zoneRate;
        string z = GetZone(distance, out zoneRate, out zoneRange);

        double volumeWeight = settings.VolumetricCoefficient * volume;
        double calculatedWeight = Math.Max(volumeWeight, weight);

        double paymentForTransportation = calculatedWeight * distance * zoneRate;
        double deliveryRate = paymentForTransportation * rate;

        double deliveryFragile = fragile ? deliveryRate * settings.FragileRate : 0;
        double deliveryInsurance = insurance ? price * settings.InsuranceRate : 0;
        double finalCost = deliveryRate + deliveryFragile + deliveryInsurance + settings.BaseFee;

        var report = new StringBuilder();
        void Say(string text = "")
        {
            Console.WriteLine(text);
            report.AppendLine(text);
        }

        Say();
        Say("--- Промежуточные расчёты ---");
        Say($"Объёмный вес{F(volumeWeight),SHIFT} кг");
        Say($"Расчётный вес (наибольший){F(calculatedWeight),SHIFT} кг");
        Say($"Зона расстояния {z} {zoneRange}");
        Say($"Тариф зоны{F(zoneRate),SHIFT} руб./(кг*км)");
        Say($"Плата за перевозку (базовая){F(paymentForTransportation),SHIFT} руб.");
        Say($"С учётом тарифа «{rateName}»{F(deliveryRate),SHIFT} руб.");
        Say($"Надбавка за хрупкость{F(deliveryFragile),SHIFT} руб.");
        Say($"Страхование{F(deliveryInsurance),SHIFT} руб.");

        Say();
        Say("--- Результат ---");
        Say($"Плата за подачу{F(settings.BaseFee),SHIFT} руб.");
        Say($"Итоговая стоимость доставки{F(finalCost),SHIFT} руб.");

        Say();
        Say("--- Интерпретация ---");
        if (volumeWeight > weight)
        {
            Say("Оплата по объёмному весу (груз лёгкий, но объёмный).");
        }
        else
        {
            Say("Оплата по обычному весу.");
        }

        Say($"Зона: {z} {zoneRange}.");

        if (insurance && price < finalCost)
        {
            Say("Внимание: стоимость доставки превышает объявленную стоимость груза.");
        }

        Say();
        Say("--- Расчёт завершён ---");
        Say();

        lastReportText = report.ToString();
        AppendJournal("Ручной расчёт", 1, finalCost);
    }

    static TariffSettings LoadTariffs()
    {
        string path = Path.Combine(dataDir, TARIFFS_FILE);
        string shown = Path.Combine(DATA_FOLDER, TARIFFS_FILE);
        TariffSettings loaded = new TariffSettings();

        try
        {
            FileInfo tariffsFile = new FileInfo(path);
            if (!tariffsFile.Exists)
            {
                Console.WriteLine($"Файл параметров {shown} не найден. Используются значения по умолчанию.");
                return loaded;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int count = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                try
                {
                    int equalsIndex = line.IndexOf('=');
                    if (equalsIndex <= 0)
                    {
                        throw new FormatException("строка не содержит пары Ключ=Значение.");
                    }

                    string key = line.Substring(0, equalsIndex).Trim();
                    string valueText = line.Substring(equalsIndex + 1).Trim();

                    double value;
                    if (!double.TryParse(valueText, NumberStyles.Float, invariant, out value))
                    {
                        throw new FormatException($"значение \"{valueText}\" не является числом.");
                    }

                    switch (key)
                    {
                        case "BaseFee": loaded.BaseFee = value; break;
                        case "VolumetricCoefficient": loaded.VolumetricCoefficient = value; break;
                        case "ZoneCityMaxKm": loaded.ZoneCityMaxKm = value; break;
                        case "ZoneRegionMaxKm": loaded.ZoneRegionMaxKm = value; break;
                        case "RateCity": loaded.RateCity = value; break;
                        case "RateRegion": loaded.RateRegion = value; break;
                        case "RateMain": loaded.RateMain = value; break;
                        case "EconomyMultiplier": loaded.EconomyMultiplier = value; break;
                        case "ExpressMultiplier": loaded.ExpressMultiplier = value; break;
                        case "FragileRate": loaded.FragileRate = value; break;
                        case "InsuranceRate": loaded.InsuranceRate = value; break;
                        default:
                            throw new FormatException($"неизвестный параметр \"{key}\".");
                    }

                    count++;
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Ошибка в строке {i + 1}: {ex.Message} Строка пропущена.");
                    LogError(TARIFFS_FILE, i + 1, ex.Message);
                }
            }

            Console.WriteLine($"Файл параметров {shown} загружен ({count} значений).");
            return loaded;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл параметров {shown} не найден. Используются значения по умолчанию.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {dataDir}). Используются значения по умолчанию.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: нет прав на чтение файла {shown}. Используются значения по умолчанию.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Используются значения по умолчанию.");
        }

        return loaded;
    }

    static void EnsureReportsFolder()
    {
        try
        {
            Directory.CreateDirectory(reportsDir);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: нет прав на создание папки {reportsDir}.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: не удалось создать папку {reportsDir}.");
        }
    }

    static void LogError(string fileName, int lineNumber, string reason)
    {
        try
        {
            Directory.CreateDirectory(reportsDir);
            string record = lineNumber > 0
                ? $"{fileName}, строка {lineNumber}: {reason}"
                : $"{fileName}: {reason}";
            File.AppendAllText(Path.Combine(reportsDir, ERRORS_FILE), record + Environment.NewLine, new UTF8Encoding(true));
        }
        catch (UnauthorizedAccessException)
        {
        }
        catch (IOException)
        {
        }
    }

    static string GetZone(double distance, out double rate, out string range)
    {
        if (distance < settings.ZoneCityMaxKm)
        {
            rate = settings.RateCity;
            range = $"(0-{Trim(settings.ZoneCityMaxKm)} км)";
            return "городская";
        }
        if (distance < settings.ZoneRegionMaxKm)
        {
            rate = settings.RateRegion;
            range = $"({Trim(settings.ZoneCityMaxKm)}-{Trim(settings.ZoneRegionMaxKm)} км)";
            return "региональная";
        }

        rate = settings.RateMain;
        range = $"(>{Trim(settings.ZoneRegionMaxKm)} км)";
        return "магистральная";
    }

    static double GetTariffMultiplier(int code, out string name)
    {
        switch (code)
        {
            case 1:
                name = "эконом";
                return settings.EconomyMultiplier;
            case 3:
                name = "экспресс";
                return settings.ExpressMultiplier;
            default:
                name = "стандарт";
                return 1.0;
        }
    }

    static string F(double value)
    {
        return value.ToString("F2", invariant);
    }

    static string Trim(double value)
    {
        return value.ToString("0.##", invariant);
    }

    static void AppendJournal(string operation, int records, double total)
    {
        string journalPath = Path.Combine(reportsDir, JOURNAL_FILE);
        string shown = Path.Combine(REPORTS_FOLDER, JOURNAL_FILE);

        try
        {
            Directory.CreateDirectory(reportsDir);
            bool needHeader = !File.Exists(journalPath) || new FileInfo(journalPath).Length == 0;

            using (StreamWriter writer = new StreamWriter(journalPath, true, new UTF8Encoding(true)))
            {
                if (needHeader)
                {
                    writer.WriteLine("Дата;Операция;Записей;Итого");
                }
                writer.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", invariant)};{operation};{records};{F(total)}");
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
    }

    static double ParseDoubleField(string text, string fieldName)
    {
        double value;
        if (!double.TryParse(text.Trim(), NumberStyles.Float, invariant, out value))
        {
            throw new FormatException($"{fieldName} \"{text.Trim()}\" не является числом.");
        }
        return value;
    }

    static Shipment ParseShipment(string line, int lineNumber, out int warnings)
    {
        warnings = 0;
        string[] fields = line.Split(';');

        if (fields.Length != 7)
        {
            throw new FormatException($"неверное число полей ({fields.Length} вместо 7).");
        }

        int number;
        if (!int.TryParse(fields[0].Trim(), NumberStyles.Integer, invariant, out number))
        {
            throw new FormatException($"номер \"{fields[0].Trim()}\" не является целым числом.");
        }

        double weight = ParseDoubleField(fields[1], "масса");
        double volume = ParseDoubleField(fields[2], "объём");
        double distance = ParseDoubleField(fields[3], "расстояние");

        int tariffCode;
        if (!int.TryParse(fields[4].Trim(), NumberStyles.Integer, invariant, out tariffCode))
        {
            throw new FormatException($"тариф \"{fields[4].Trim()}\" не является целым числом.");
        }

        int fragileFlag;
        if (!int.TryParse(fields[5].Trim(), NumberStyles.Integer, invariant, out fragileFlag))
        {
            throw new FormatException($"поле «Хрупкий» \"{fields[5].Trim()}\" не является целым числом.");
        }

        double declaredValue = ParseDoubleField(fields[6], "объявленная стоимость");

        Shipment shipment = new Shipment();

        if (weight <= shipment.MinWeight)
        {
            throw new FormatException("масса должна быть больше 0.");
        }
        if (weight > shipment.MaxWeight)
        {
            throw new FormatException("масса свыше 20 000 кг — требуется спецтранспорт, расчёт невозможен.");
        }
        if (volume <= shipment.MinVolume)
        {
            throw new FormatException("объём должен быть больше 0.");
        }
        if (volume > shipment.MaxVolume)
        {
            throw new FormatException("объём свыше 90 м3 — расчёт невозможен.");
        }
        if (distance <= shipment.MinDistance)
        {
            throw new FormatException("расстояние должно быть больше 0.");
        }
        if (distance > shipment.MaxDistance)
        {
            throw new FormatException("расстояние свыше 10 000 км — расчёт невозможен.");
        }
        if (declaredValue < 0)
        {
            throw new FormatException("объявленная стоимость не может быть отрицательной.");
        }
        if (fragileFlag != 0 && fragileFlag != 1)
        {
            throw new FormatException("поле «Хрупкий» должно содержать 0 или 1.");
        }

        if (tariffCode < 1 || tariffCode > 3)
        {
            warnings++;
            string warning = $"неизвестный код тарифа \"{tariffCode}\", применён тариф «стандарт».";
            LogError(SHIPMENTS_FILE, lineNumber, warning);
            Console.WriteLine($"Предупреждение в строке {lineNumber}: {warning}");
            tariffCode = 2;
        }

        shipment.Number = number;
        shipment.Weight = weight;
        shipment.Volume = volume;
        shipment.Distance = distance;
        shipment.TariffCode = tariffCode;
        shipment.Fragile = fragileFlag == 1;
        shipment.DeclaredValue = declaredValue;

        return shipment;
    }

    static ShipmentResult CalculateShipment(Shipment shipment)
    {
        ShipmentResult result = new ShipmentResult();
        result.Data = shipment;

        string zoneRange;
        double zoneRate;
        result.Zone = GetZone(shipment.Distance, out zoneRate, out zoneRange);
        result.ZoneRange = zoneRange;
        result.ZoneRate = zoneRate;

        result.VolumeWeight = settings.VolumetricCoefficient * shipment.Volume;
        result.CalculatedWeight = Math.Max(result.VolumeWeight, shipment.Weight);

        string tariffName;
        result.TariffMultiplier = GetTariffMultiplier(shipment.TariffCode, out tariffName);
        result.TariffName = tariffName;

        double transportation = result.CalculatedWeight * shipment.Distance * zoneRate;
        result.Transport = transportation * result.TariffMultiplier;
        result.Surcharge = shipment.Fragile ? result.Transport * settings.FragileRate : 0;
        result.Insurance = shipment.DeclaredValue > 0 ? shipment.DeclaredValue * settings.InsuranceRate : 0;
        result.Total = result.Transport + result.Surcharge + result.Insurance + settings.BaseFee;

        return result;
    }

    static void BatchFromFile()
    {
        string path = Path.Combine(dataDir, SHIPMENTS_FILE);
        string shown = Path.Combine(DATA_FOLDER, SHIPMENTS_FILE);

        Console.WriteLine($"Чтение {shown}...");

        if (!Directory.Exists(dataDir))
        {
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {dataDir}).");
            Console.WriteLine("Введите данные вручную (пункты 1–3) или создайте файл data\\shipments.csv.");
            return;
        }
        if (!File.Exists(path))
        {
            Console.WriteLine($"Файл {shown} не найден. Введите данные вручную (пункты 1–3) или создайте файл.");
            return;
        }

        var results = new List<ShipmentResult>();
        int read = 0;
        int skipped = 0;
        int warnings = 0;

        try
        {
            using (StreamReader reader = new StreamReader(path, Encoding.UTF8, true))
            {
                string line;
                bool headerSkipped = false;
                int lineNumber = 0;

                while ((line = reader.ReadLine()) != null)
                {
                    lineNumber++;

                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    if (!headerSkipped)
                    {
                        headerSkipped = true;
                        continue;
                    }

                    read++;

                    try
                    {
                        int lineWarnings;
                        Shipment shipment = ParseShipment(line, lineNumber, out lineWarnings);
                        warnings += lineWarnings;
                        results.Add(CalculateShipment(shipment));
                    }
                    catch (FormatException ex)
                    {
                        skipped++;
                        Console.WriteLine($"Ошибка в строке {lineNumber}: {ex.Message} Строка пропущена.");
                        LogError(SHIPMENTS_FILE, lineNumber, ex.Message);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        skipped++;
                        string reason = "неверное число полей.";
                        Console.WriteLine($"Ошибка в строке {lineNumber}: {reason} Строка пропущена.");
                        LogError(SHIPMENTS_FILE, lineNumber, reason);
                    }
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Файл {shown} не найден. Введите данные вручную (пункты 1–3).");
            return;
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {dataDir}).");
            return;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: нет прав на чтение файла {shown}. Возврат в меню.");
            return;
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            return;
        }

        string processedMessage = $"Прочитано строк: {read}, обработано: {results.Count}, пропущено: {skipped}";
        if (skipped > 0 || warnings > 0)
        {
            processedMessage += $" (см. {Path.Combine(REPORTS_FOLDER, ERRORS_FILE)}).";
        }
        else
        {
            processedMessage += ".";
        }
        Console.WriteLine(processedMessage);

        if (results.Count == 0)
        {
            Console.WriteLine("Нет записей для расчёта.");
            return;
        }

        var report = new StringBuilder();

        Console.WriteLine();
        Console.WriteLine("--- Расчёт партии ---");
        report.AppendLine("--- Расчёт партии ---");

        string header = string.Format("{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
            "№", "Расч. вес", "Зона", "Перевозка", "Надбавки", "Страх.", "Итого");
        Console.WriteLine(header);
        report.AppendLine(header);

        double batchTotal = 0;
        foreach (ShipmentResult result in results)
        {
            batchTotal += result.Total;

            string row = string.Format("{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
                result.Data.Number,
                F(result.CalculatedWeight) + " кг",
                result.Zone,
                F(result.Transport),
                F(result.Surcharge),
                F(result.Insurance),
                F(result.Total) + " руб.");
            Console.WriteLine(row);
            report.AppendLine(row);
        }

        string totalLine = "   Итого по партии".PadRight(66) + (F(batchTotal) + " руб.").PadLeft(16);
        Console.WriteLine(totalLine);
        report.AppendLine(totalLine);

        Console.WriteLine();
        Console.WriteLine("--- Интерпретация ---");
        report.AppendLine();
        report.AppendLine("--- Интерпретация ---");

        var volumePaid = new List<int>();
        foreach (ShipmentResult result in results)
        {
            if (result.VolumeWeight > result.Data.Weight)
            {
                volumePaid.Add(result.Data.Number);
            }
        }

        string interpretation = volumePaid.Count > 0
            ? $"По объёмному весу оплачиваются грузы: {string.Join(", ", volumePaid)}."
            : "Грузов, оплачиваемых по объёмному весу, нет.";
        Console.WriteLine(interpretation);
        report.AppendLine(interpretation);

        report.AppendLine();
        report.AppendLine("--- Детализация по грузам ---");
        foreach (ShipmentResult result in results)
        {
            report.AppendLine(
                $"Груз {result.Data.Number}: масса {F(result.Data.Weight)} кг, объём {F(result.Data.Volume)} м3, " +
                $"объёмный вес {F(result.VolumeWeight)} кг, расчётный вес {F(result.CalculatedWeight)} кг, " +
                $"расстояние {F(result.Data.Distance)} км, зона {result.Zone} {result.ZoneRange}, " +
                $"тариф «{result.TariffName}» x{F(result.TariffMultiplier)}, перевозка {F(result.Transport)} руб., " +
                $"надбавки {F(result.Surcharge)} руб., страхование {F(result.Insurance)} руб., итого {F(result.Total)} руб.");
        }

        lastReportText = report.ToString();

        SaveInvoiceCsv(results, batchTotal);
        AppendJournal("Партия грузов", results.Count, batchTotal);

        Console.WriteLine();
        Console.WriteLine("--- Расчёт завершён ---");
        Console.WriteLine();
    }

    static void SaveInvoiceCsv(List<ShipmentResult> results, double batchTotal)
    {
        string fileName = $"invoice_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", invariant)}.csv";
        string path = Path.Combine(reportsDir, fileName);
        string shown = Path.Combine(REPORTS_FOLDER, fileName);

        var csv = new StringBuilder();
        csv.AppendLine("Номер;Расчётный вес;Зона;Перевозка;Надбавки;Страхование;Итого");

        foreach (ShipmentResult result in results)
        {
            csv.AppendLine(
                $"{result.Data.Number};{F(result.CalculatedWeight)};{result.Zone};" +
                $"{F(result.Transport)};{F(result.Surcharge)};{F(result.Insurance)};{F(result.Total)}");
        }

        csv.AppendLine($";;;;;Итого по партии;{F(batchTotal)}");

        try
        {
            Directory.CreateDirectory(reportsDir);
            File.WriteAllText(path, csv.ToString(), new UTF8Encoding(true));
            Console.WriteLine($"Отчёт сохранён: {shown}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
    }

    static void SaveLastReportToText()
    {
        if (lastReportText.Length == 0)
        {
            Console.WriteLine("Нет расчётов для сохранения. Сначала выполните пункт 4 или 6.");
            return;
        }

        string fileName = $"report_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", invariant)}.txt";
        string path = Path.Combine(reportsDir, fileName);
        string shown = Path.Combine(REPORTS_FOLDER, fileName);

        try
        {
            Directory.CreateDirectory(reportsDir);

            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("ОТЧЁТ О СТОИМОСТИ АВТОДОСТАВКИ ГРУЗА");
                writer.WriteLine($"Дата формирования: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", invariant)}");
                writer.WriteLine(new string('=', 60));
                writer.Write(lastReportText);
            }

            FileInfo reportFile = new FileInfo(path);
            if (!reportFile.Exists || reportFile.Length == 0)
            {
                Console.WriteLine("Ошибка: отчёт не сохранён.");
                return;
            }

            Console.WriteLine($"Отчёт сохранён: {shown}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Ошибка: папка {reportsDir} не найдена.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
    }

    static public void Main(string[] args)
    {
        byte choisePlayer = 1;
        double weight = 0, volume = 0, distance = 0, rate = 1.0, price = 0;
        bool fragile = false, insurance = false;
        string rateName = "стандарт";

        Console.WriteLine("=====================================================");
        Console.WriteLine("         РАСЧЁТ СТОИМОСТИ АВТОДОСТАВКИ ГРУЗА         ");
        Console.WriteLine("=====================================================");

        EnsureReportsFolder();
        settings = LoadTariffs();

        Console.WriteLine("   1. Ввести параметры груза и маршрута");
        Console.WriteLine("   2. Выбрать тариф");
        Console.WriteLine("   3. Настроить надбавки");
        Console.WriteLine("   4. Рассчитать стоимость");
        Console.WriteLine("   5. Загрузить тарифную сетку из файла");
        Console.WriteLine("   6. Рассчитать партию грузов из файла");
        Console.WriteLine("   7. Сохранить последний расчёт в отчёт (.txt)");
        Console.WriteLine("   0. Выход");
        Console.WriteLine("-----------------------------------------------------");

        do
        {
            Console.Write("Выберете пункт меню: ");

            while (!byte.TryParse(Console.ReadLine(), out choisePlayer))
            {
                Console.Write("Введите корректное значение!\nВыберете пункт меню: ");
            }

            switch (choisePlayer)
            {
                case 1:
                    Parameters(out weight, out volume, out distance);
                    break;

                case 2:
                    SelectingAPlan(out rate, out rateName);
                    break;

                case 3:
                    ConfigureAllowances(out fragile, out insurance, out price);
                    break;

                case 4:
                    Calculation(rateName, rate, fragile, insurance, price, weight, volume, distance);
                    break;

                case 5:
                    settings = LoadTariffs();
                    break;

                case 6:
                    BatchFromFile();
                    break;

                case 7:
                    SaveLastReportToText();
                    break;

                case 0:
                    Console.WriteLine("Работа программы завершена.");
                    break;

                default:
                    Console.WriteLine("Такого пункта меню нет.");
                    break;
            }
        } while (choisePlayer != 0);
    }
}

class TariffSettings
{
    public double BaseFee = 1500;
    public double VolumetricCoefficient = 250;
    public double ZoneCityMaxKm = 100;
    public double ZoneRegionMaxKm = 1000;
    public double RateCity = 0.20;
    public double RateRegion = 0.12;
    public double RateMain = 0.09;
    public double EconomyMultiplier = 0.8;
    public double ExpressMultiplier = 1.5;
    public double FragileRate = 0.20;
    public double InsuranceRate = 0.01;
}

class Shipment
{
    public int MinWeight = 0;
    public int MaxWeight = 20_000;
    public int MinVolume = 0;
    public int MaxVolume = 90;
    public int MinDistance = 0;
    public int MaxDistance = 10_000;
    public int Number;
    public double Weight;
    public double Volume;
    public double Distance;
    public int TariffCode;
    public bool Fragile;
    public double DeclaredValue;
}

class ShipmentResult
{
    public Shipment Data;
    public double VolumeWeight;
    public double CalculatedWeight;
    public string Zone;
    public string ZoneRange;
    public double ZoneRate;
    public string TariffName;
    public double TariffMultiplier;
    public double Transport;
    public double Surcharge;
    public double Insurance;
    public double Total;
}
