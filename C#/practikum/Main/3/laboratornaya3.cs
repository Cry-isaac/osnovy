using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{

    #region constants
    const string DATA_FOLDER = "data";
    const string REPORTS_FOLDER = "reports";
    const string TARIFFS_FILE = "tariffs.txt";
    const string SHIPMENTS_FILE = "shipments.csv";
    const string ERRORS_LOG = "errors.log";
    const string JOURNAL_FILE = "journal.csv";
    static readonly string BaseDirectory = AppDomain.CurrentDomain.BaseDirectory;

    static string DataDirectory
    {
        get { return FindDataDirectory(); }
    }

    static readonly string ReportsDirectory = ResolveReportsDirectory();
    static string ResolveReportsDirectory()
    {
        string tempRoot = Path.GetTempPath();
        bool isTemporaryRunfile =
            BaseDirectory.StartsWith(tempRoot, StringComparison.OrdinalIgnoreCase) &&
            BaseDirectory.IndexOf("runfile", StringComparison.OrdinalIgnoreCase) >= 0;

        if (isTemporaryRunfile)
        {
            return Path.Combine(Directory.GetCurrentDirectory(), REPORTS_FOLDER);
        }

        return Path.Combine(BaseDirectory, REPORTS_FOLDER);
    }

    static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
    static readonly CultureInfo RuCulture = new CultureInfo("ru-RU");

    static TariffSettings settings = new TariffSettings();

    static string lastReportText = "";
    static bool hasLastReport = false;
    #endregion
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
        const string PROMPT = "Тариф (1 - эконом, 2 - стандарт, 3 - экспресс): ";

        var RATES = new Dictionary<int, (string Name, double Coef)>
        {
            { 1, ("эконом", settings.EconomyMultiplier) },
            { 2, ("стандарт", settings.StandardMultiplier) },
            { 3, ("экспресс", settings.ExpressMultiplier) }
        };

        Console.Write(PROMPT);

        byte choicePlayer = 2;

        while (!byte.TryParse(Console.ReadLine(), out choicePlayer) || !RATES.ContainsKey(choicePlayer))
        {
            Console.Write("Введите корректное значение!\n" + PROMPT);
        }

        rate = RATES[choicePlayer].Coef;
        rateName = RATES[choicePlayer].Name;
        Console.WriteLine($"Выбран тариф «{rateName}», множитель {NumRu(rate)}.\n");
    }

    static void ConfigureAllowances(out bool fragile, out bool insurance, out double price)
    {
        const double PRICE_MIN = 0;
        const string PRICE = "Объявленная стоимость груза (руб.): ";
        const string ERROR_MIN = "Ошибка: {0} ниже предела, расчёт невозможен. Повторите ввод.";

        fragile = CheckBool("Хрупкий груз? (д/н): ");
        insurance = CheckBool("Страховать груз? (д/н): ");

        price = CheckNumber(PRICE, "", ERROR_MIN, PRICE_MIN);
        Console.WriteLine("Надбавки сохранены.\n");

    }

    static void Calculation(string rateName, double rate, bool fragile, bool insurance, double price, double weight, double volume, double distance)
    {
        const int SHIFT = 35;

        var report = new StringBuilder();
        void Say(string text = "")
        {
            Console.WriteLine(text);
            report.AppendLine(text);
        }

        void SayBoth(string consoleText, string reportText)
        {
            Console.WriteLine(consoleText);
            report.AppendLine(reportText);
        }

        void SayNum(string label, double value, string suffix = "", int shift = SHIFT)
        {
            Console.WriteLine(label + NumRu(value).PadLeft(shift) + suffix);
            report.AppendLine(label + Num(value).PadLeft(shift) + suffix);
        }

        string zoneRange;
        double zoneRate;
        string zone = GetZone(distance, out zoneRate, out zoneRange);

        double volumeWeight = settings.VolumetricCoefficient * volume;
        double calculatedWeight = Math.Max(volumeWeight, weight);

        double paymentForTransportation = calculatedWeight * distance * zoneRate;
        double deliveryRate = paymentForTransportation * rate;

        double deliveryFragile = fragile ? deliveryRate * settings.FragileRate : 0;
        double deliveryInsurance = insurance ? price * settings.InsuranceRate : 0;
        double finalCost = deliveryRate + deliveryFragile + deliveryInsurance + settings.BaseFee;

        Say();
        Say("--- Промежуточные расчёты ---");
        SayNum("Объёмный вес", volumeWeight, " кг");
        SayNum("Расчётный вес (наибольший)", calculatedWeight, " кг");
        Say($"Зона расстояния {zone} {zoneRange}");
        SayNum("Тариф зоны", zoneRate, " руб./(кг*км)");
        SayNum("Плата за перевозку (базовая)", paymentForTransportation, " руб.");
        SayBoth($"С учётом тарифа «{rateName}»{NumRu(deliveryRate),SHIFT} руб.",
                $"С учётом тарифа «{rateName}»{Num(deliveryRate),SHIFT} руб.");
        SayNum("Надбавка за хрупкость", deliveryFragile, " руб.");
        SayNum("Страхование", deliveryInsurance, " руб.");

        Say("\n--- Результат --- ");
        SayNum("Плата за подачу", settings.BaseFee, " руб.");
        SayNum("Итоговая стоимость доставки", finalCost, " руб.", SHIFT - 1);

        Say("\n--- Интерпретация ---");
        if (volumeWeight > weight)
        {
            Say("Оплата по объёмному весу (груз лёгкий, но объёмный).");
        }
        else
        {
            Say("Оплата по обычному весу.");
        }

        Say($"Зона: {zone} {zoneRange}.");

        if (insurance && price < finalCost)
        {
            Say("Внимание: стоимость доставки превышает объявленную стоимость груза.");
        }

        Say("\n--- Расчёт завершён ---\n");

        lastReportText = report.ToString();
        hasLastReport = true;

        AppendJournal("Ручной расчёт", 1, finalCost);
    }

    static string FindDataDirectory()
    {
        string[] starts = { BaseDirectory, Directory.GetCurrentDirectory() };
        string fallback = "";

        foreach (string start in starts)
        {
            DirectoryInfo dir;
            try
            {
                dir = new DirectoryInfo(start);
            }
            catch (ArgumentException)
            {
                continue;
            }

            for (int level = 0; level < 8 && dir != null; level++)
            {
                string candidate = Path.Combine(dir.FullName, DATA_FOLDER);

                if (Directory.Exists(candidate))
                {
                    if (File.Exists(Path.Combine(candidate, TARIFFS_FILE)) ||
                        File.Exists(Path.Combine(candidate, SHIPMENTS_FILE)))
                    {
                        return candidate;
                    }

                    if (fallback.Length == 0)
                    {
                        fallback = candidate;
                    }
                }

                dir = dir.Parent;
            }
        }

        return fallback.Length > 0 ? fallback : Path.Combine(BaseDirectory, DATA_FOLDER);
    }

    static void EnsureReportsFolder()
    {
        try
        {
            Directory.CreateDirectory(ReportsDirectory);
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: нет прав на создание папки {ReportsDirectory}.");
        }
        catch (IOException)
        {
            Console.WriteLine($"Ошибка: не удалось создать папку {ReportsDirectory}.");
        }
    }

    static TariffSettings LoadTariffs()
    {
        string path = Path.Combine(DataDirectory, TARIFFS_FILE);
        string shown = Path.Combine(DATA_FOLDER, TARIFFS_FILE);
        TariffSettings loaded = new TariffSettings();

        try
        {
            FileInfo tariffsFile = new FileInfo(path);
            if (!tariffsFile.Exists)
            {
                Console.WriteLine($"Файл параметров {shown} не найден. Используются значения по умолчанию.");
                Console.WriteLine($"Путь поиска: {path}");
                return loaded;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            var loadedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int count = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }

                int equalsIndex = line.IndexOf('=');
                if (equalsIndex <= 0)
                {
                    LogError(TARIFFS_FILE, i + 1, "строка не содержит пары Ключ=Значение");
                    continue;
                }

                string key = line.Substring(0, equalsIndex).Trim();
                string valueText = line.Substring(equalsIndex + 1).Trim();

                double value;
                if (!double.TryParse(valueText, NumberStyles.Float, Invariant, out value))
                {
                    LogError(TARIFFS_FILE, i + 1, $"значение \"{valueText}\" не является числом");
                    continue;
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
                        LogError(TARIFFS_FILE, i + 1, $"неизвестный параметр \"{key}\"");
                        continue;
                }

                loadedKeys.Add(key);
                count++;
            }

            string[] requiredKeys =
            {
                "BaseFee", "VolumetricCoefficient", "ZoneCityMaxKm", "ZoneRegionMaxKm",
                "RateCity", "RateRegion", "RateMain", "EconomyMultiplier",
                "ExpressMultiplier", "FragileRate", "InsuranceRate"
            };

            var missingKeys = new List<string>();
            foreach (string requiredKey in requiredKeys)
            {
                if (!loadedKeys.Contains(requiredKey))
                {
                    missingKeys.Add(requiredKey);
                }
            }

            if (missingKeys.Count > 0)
            {
                Console.WriteLine($"В файле параметров {shown} не загружены: {string.Join(", ", missingKeys)}. " +
                                  "Для них используются значения по умолчанию.");
            }

            string reason;
            if (!ValidateSettings(loaded, out reason))
            {
                LogError(TARIFFS_FILE, 0, reason);
                Console.WriteLine($"Ошибка в файле параметров {shown}: {reason}. Используются значения по умолчанию.");
                return new TariffSettings();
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
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {DataDirectory}). Используются значения по умолчанию.");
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

    static bool ValidateSettings(TariffSettings s, out string reason)
    {
        if (s.BaseFee < 0)
        {
            reason = "плата за подачу не может быть отрицательной";
            return false;
        }
        if (s.VolumetricCoefficient <= 0)
        {
            reason = "коэффициент объёмного веса должен быть больше 0";
            return false;
        }
        if (s.ZoneCityMaxKm <= 0 || s.ZoneRegionMaxKm <= s.ZoneCityMaxKm)
        {
            reason = "границы зон расстояний заданы неверно";
            return false;
        }
        if (s.RateCity <= 0 || s.RateRegion <= 0 || s.RateMain <= 0)
        {
            reason = "тарифы зон должны быть больше 0";
            return false;
        }
        if (s.EconomyMultiplier <= 0 || s.StandardMultiplier <= 0 || s.ExpressMultiplier <= 0)
        {
            reason = "множители тарифов должны быть больше 0";
            return false;
        }
        if (s.FragileRate < 0 || s.FragileRate > 1)
        {
            reason = "надбавка за хрупкость должна быть в диапазоне 0..1";
            return false;
        }
        if (s.InsuranceRate < 0 || s.InsuranceRate > 1)
        {
            reason = "ставка страхования должна быть в диапазоне 0..1";
            return false;
        }

        reason = "";
        return true;
    }

    static void LogError(string fileName, int lineNumber, string reason)
    {
        try
        {
            Directory.CreateDirectory(ReportsDirectory);
            string record = lineNumber > 0
                ? $"{fileName}, строка {lineNumber}: {reason}"
                : $"{fileName}: {reason}";
            File.AppendAllText(Path.Combine(ReportsDirectory, ERRORS_LOG), record + Environment.NewLine, new UTF8Encoding(true));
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
            range = $"(0-{TrimNum(settings.ZoneCityMaxKm)} км)";
            return "городская";
        }
        if (distance < settings.ZoneRegionMaxKm)
        {
            rate = settings.RateRegion;
            range = $"({TrimNum(settings.ZoneCityMaxKm)}-{TrimNum(settings.ZoneRegionMaxKm)} км)";
            return "региональная";
        }

        rate = settings.RateMain;
        range = $"(>{TrimNum(settings.ZoneRegionMaxKm)} км)";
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
                return settings.StandardMultiplier;
        }
    }

    static string Num(double value)
    {
        return value.ToString("F2", Invariant);
    }

    static string NumRu(double value)
    {
        return value.ToString("N2", RuCulture);
    }

    static string TrimNum(double value)
    {
        return value.ToString("0.##", Invariant);
    }

    static void AppendJournal(string operation, int records, double total)
    {
        string journalPath = Path.Combine(ReportsDirectory, JOURNAL_FILE);
        string shown = Path.Combine(REPORTS_FOLDER, JOURNAL_FILE);

        try
        {
            Directory.CreateDirectory(ReportsDirectory);
            bool needHeader = !File.Exists(journalPath) || new FileInfo(journalPath).Length == 0;

            using (StreamWriter writer = new StreamWriter(journalPath, true, new UTF8Encoding(true)))
            {
                if (needHeader)
                {
                    writer.WriteLine("Дата;Операция;Записей;Итого");
                }
                writer.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Invariant)};{operation};{records};{Num(total)}");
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
        if (!double.TryParse(text.Trim(), NumberStyles.Float, Invariant, out value))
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
        if (!int.TryParse(fields[0].Trim(), NumberStyles.Integer, Invariant, out number))
        {
            throw new FormatException($"номер \"{fields[0].Trim()}\" не является целым числом.");
        }

        double weight = ParseDoubleField(fields[1], "масса");
        double volume = ParseDoubleField(fields[2], "объём");
        double distance = ParseDoubleField(fields[3], "расстояние");

        int tariffCode;
        if (!int.TryParse(fields[4].Trim(), NumberStyles.Integer, Invariant, out tariffCode))
        {
            throw new FormatException($"тариф \"{fields[4].Trim()}\" не является целым числом.");
        }

        int fragileFlag;
        if (!int.TryParse(fields[5].Trim(), NumberStyles.Integer, Invariant, out fragileFlag))
        {
            throw new FormatException($"поле «хрупкий» \"{fields[5].Trim()}\" не является целым числом.");
        }

        double declaredValue = ParseDoubleField(fields[6], "объявленная стоимость");

        if (weight <= 0)
        {
            throw new FormatException("масса должна быть больше 0.");
        }
        if (weight > 20_000)
        {
            throw new FormatException("масса свыше 20 000 кг — требуется спецтранспорт, расчёт невозможен.");
        }
        if (volume <= 0)
        {
            throw new FormatException("объём должен быть больше 0.");
        }
        if (volume > 90)
        {
            throw new FormatException("объём свыше 90 м3 — расчёт невозможен.");
        }
        if (distance <= 0)
        {
            throw new FormatException("расстояние должно быть больше 0.");
        }
        if (distance > 10_000)
        {
            throw new FormatException("расстояние свыше 10 000 км — расчёт невозможен.");
        }
        if (declaredValue < 0)
        {
            throw new FormatException("объявленная стоимость не может быть отрицательной.");
        }
        if (fragileFlag != 0 && fragileFlag != 1)
        {
            throw new FormatException("поле «хрупкий» должно содержать 0 или 1.");
        }

        if (tariffCode < 1 || tariffCode > 3)
        {
            warnings++;
            string warning = $"неизвестный код тарифа \"{tariffCode}\", применён тариф «стандарт»";
            LogError(SHIPMENTS_FILE, lineNumber, warning);
            Console.WriteLine($"Предупреждение в строке {lineNumber}: {warning}.");
            tariffCode = 2;
        }

        Shipment shipment = new Shipment();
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
        string path = Path.Combine(DataDirectory, SHIPMENTS_FILE);
        string shown = Path.Combine(DATA_FOLDER, SHIPMENTS_FILE);

        Console.WriteLine($"Чтение {shown}...");

        if (!Directory.Exists(DataDirectory))
        {
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {DataDirectory}).");
            Console.WriteLine("Создайте папку data и файл shipments.csv или введите данные вручную (пункты 1–3).");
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
            Console.WriteLine($"Папка {DATA_FOLDER} не найдена (путь: {DataDirectory}).");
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
            processedMessage += $" (см. {Path.Combine(REPORTS_FOLDER, ERRORS_LOG)}).";
        }
        else
        {
            processedMessage += ".";
        }
        Console.WriteLine(processedMessage);

        if (warnings > 0)
        {
            Console.WriteLine($"Предупреждений: {warnings}.");
        }

        if (results.Count == 0)
        {
            Console.WriteLine("Нет записей для расчёта.");
            return;
        }

        var report = new StringBuilder();
        void Say(string text)
        {
            Console.WriteLine(text);
            report.AppendLine(text);
        }

        void SayBoth(string consoleText, string reportText)
        {
            Console.WriteLine(consoleText);
            report.AppendLine(reportText);
        }

        Say("");
        Say("--- Расчёт партии ---");

        string header = string.Format("{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
            "№", "Расч. вес", "Зона", "Перевозка", "Надбавки", "Страх.", "Итого");
        Say(header);

        double batchTotal = 0;

        foreach (ShipmentResult result in results)
        {
            batchTotal += result.Total;

            string rowConsole = string.Format("{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
                result.Data.Number,
                NumRu(result.CalculatedWeight) + " кг",
                result.Zone,
                NumRu(result.Transport),
                NumRu(result.Surcharge),
                NumRu(result.Insurance),
                NumRu(result.Total) + " руб.");

            string rowReport = string.Format("{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
                result.Data.Number,
                Num(result.CalculatedWeight) + " кг",
                result.Zone,
                Num(result.Transport),
                Num(result.Surcharge),
                Num(result.Insurance),
                Num(result.Total) + " руб.");

            SayBoth(rowConsole, rowReport);
        }

        string totalLineConsole = "Итого по партии".PadRight(35) + NumRu(batchTotal).PadLeft(12) + " руб.";
        string totalLineReport = "Итого по партии".PadRight(35) + Num(batchTotal).PadLeft(12) + " руб.";
        SayBoth(totalLineConsole, totalLineReport);

        Say("");
        Say("--- Интерпретация ---");

        var volumePaid = new List<int>();
        foreach (ShipmentResult result in results)
        {
            if (result.VolumeWeight > result.Data.Weight)
            {
                volumePaid.Add(result.Data.Number);
            }
        }

        if (volumePaid.Count > 0)
        {
            Say($"По объёмному весу оплачиваются грузы: {string.Join(", ", volumePaid)}.");
        }
        else
        {
            Say("Грузов, оплачиваемых по объёмному весу, нет.");
        }

        report.AppendLine();
        report.AppendLine("--- Детализация по грузам ---");
        foreach (ShipmentResult result in results)
        {
            report.AppendLine(
                $"Груз {result.Data.Number}: масса {Num(result.Data.Weight)} кг, объём {Num(result.Data.Volume)} м3, " +
                $"объёмный вес {Num(result.VolumeWeight)} кг, расчётный вес {Num(result.CalculatedWeight)} кг, " +
                $"расстояние {Num(result.Data.Distance)} км, зона {result.Zone} {result.ZoneRange}, " +
                $"тариф «{result.TariffName}» x{Num(result.TariffMultiplier)}, перевозка {Num(result.Transport)} руб., " +
                $"надбавки {Num(result.Surcharge)} руб., страхование {Num(result.Insurance)} руб., итого {Num(result.Total)} руб.");
        }

        lastReportText = report.ToString();
        hasLastReport = true;

        SaveInvoiceCsv(results, batchTotal);
        AppendJournal("Партия грузов", results.Count, batchTotal);

        Console.WriteLine("\n--- Расчёт завершён ---\n");
    }

    static void SaveInvoiceCsv(List<ShipmentResult> results, double batchTotal)
    {
        string fileName = $"invoice_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", Invariant)}.csv";
        string path = Path.Combine(ReportsDirectory, fileName);
        string shown = Path.Combine(REPORTS_FOLDER, fileName);

        var csv = new StringBuilder();
        csv.AppendLine("Номер;Расчётный вес;Зона;Перевозка;Надбавки;Страхование;Итого");

        foreach (ShipmentResult result in results)
        {
            csv.AppendLine(
                $"{result.Data.Number};{Num(result.CalculatedWeight)};{result.Zone};" +
                $"{Num(result.Transport)};{Num(result.Surcharge)};{Num(result.Insurance)};{Num(result.Total)}");
        }

        csv.AppendLine($";;;;;Итого по партии;{Num(batchTotal)}");

        try
        {
            Directory.CreateDirectory(ReportsDirectory);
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
        if (!hasLastReport || lastReportText.Length == 0)
        {
            Console.WriteLine("Нет расчётов для сохранения. Сначала выполните пункт 4 или 6.");
            return;
        }

        string fileName = $"report_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", Invariant)}.txt";
        string path = Path.Combine(ReportsDirectory, fileName);
        string shown = Path.Combine(REPORTS_FOLDER, fileName);

        try
        {
            Directory.CreateDirectory(ReportsDirectory);

            using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine("ОТЧЁТ О СТОИМОСТИ АВТОДОСТАВКИ ГРУЗА");
                writer.WriteLine($"Сформирован: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", Invariant)}");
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
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine($"Ошибка: папка {ReportsDirectory} не найдена.");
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
    public double StandardMultiplier = 1.0;
    public double ExpressMultiplier = 1.5;
    public double FragileRate = 0.20;
    public double InsuranceRate = 0.01;
}

class Shipment
{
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
    public Shipment Data = new Shipment();
    public double VolumeWeight;
    public double CalculatedWeight;
    public string Zone = "";
    public string ZoneRange = "";
    public double ZoneRate;
    public string TariffName = "";
    public double TariffMultiplier;
    public double Transport;
    public double Surcharge;
    public double Insurance;
    public double Total;
}
