using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DeliveryApp.Models;
using DeliveryApp.Services;

namespace DeliveryApp.Data
{
    public sealed class CsvShipmentRepository : IShipmentRepository
    {
        public const string DataFolder = "data";
        public const string ReportsFolder = "reports";
        public const string TariffsFile = "tariffs.txt";
        public const string ShipmentsFile = "shipments.csv";
        public const string JournalFile = "journal.csv";
        public const string ErrorsFile = "errors.log";

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private readonly string dataDirectory;
        private readonly string reportsDirectory;

        public CsvShipmentRepository(string dataDirectory, string reportsDirectory)
        {
            this.dataDirectory = dataDirectory ?? throw new ArgumentNullException(nameof(dataDirectory));
            this.reportsDirectory = reportsDirectory ?? throw new ArgumentNullException(nameof(reportsDirectory));
        }

        public TariffLoadResult LoadTariffs()
        {
            TariffConfig config = new TariffConfig();
            List<string> messages = new List<string>();
            string path = Path.Combine(dataDirectory, TariffsFile);
            string shown = Path.Combine(DataFolder, TariffsFile);

            try
            {
                FileInfo file = new FileInfo(path);
                if (!file.Exists)
                {
                    messages.Add($"Файл параметров {shown} не найден. Используются значения по умолчанию.");
                    return new TariffLoadResult(config, messages, 0);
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

                        if (!double.TryParse(valueText, NumberStyles.Float, Invariant, out value))
                        {
                            throw new FormatException($"значение \"{valueText}\" не является числом.");
                        }

                        switch (key)
                        {
                            case "BaseFee": config.BaseFee = value; break;
                            case "VolumetricCoefficient": config.VolumetricCoefficient = value; break;
                            case "ZoneCityMaxKm": config.ZoneCityMaxKm = value; break;
                            case "ZoneRegionMaxKm": config.ZoneRegionMaxKm = value; break;
                            case "RateCity": config.RateCity = value; break;
                            case "RateRegion": config.RateRegion = value; break;
                            case "RateMain": config.RateMain = value; break;
                            case "EconomyMultiplier": config.EconomyMultiplier = value; break;
                            case "ExpressMultiplier": config.ExpressMultiplier = value; break;
                            case "FragileRate": config.FragileRate = value; break;
                            case "InsuranceRate": config.InsuranceRate = value; break;
                            default:
                                throw new FormatException($"неизвестный параметр \"{key}\".");
                        }

                        count++;
                    }
                    catch (FormatException ex)
                    {
                        messages.Add($"Ошибка в строке {i + 1}: {ex.Message} Строка пропущена.");
                        LogError(TariffsFile, i + 1, ex.Message);
                    }
                }

                messages.Add($"Файл параметров {shown} загружен ({count} значений).");
                return new TariffLoadResult(config, messages, count);
            }
            catch (FileNotFoundException)
            {
                messages.Add($"Файл параметров {shown} не найден. Используются значения по умолчанию.");
            }
            catch (DirectoryNotFoundException)
            {
                messages.Add($"Папка {DataFolder} не найдена (путь: {dataDirectory}). Используются значения по умолчанию.");
            }
            catch (UnauthorizedAccessException)
            {
                messages.Add($"Ошибка: нет прав на чтение файла {shown}. Используются значения по умолчанию.");
            }
            catch (IOException)
            {
                messages.Add($"Ошибка: файл {shown} занят другой программой. Используются значения по умолчанию.");
            }

            return new TariffLoadResult(config, messages, 0);
        }

        public ShipmentLoadResult LoadShipments(
            IReadOnlyDictionary<int, Tariff> tariffs,
            IReadOnlyList<ISurchargeOption> surchargeOptions)
        {
            if (tariffs == null)
            {
                throw new ArgumentNullException(nameof(tariffs));
            }
            if (surchargeOptions == null)
            {
                throw new ArgumentNullException(nameof(surchargeOptions));
            }

            ShipmentLoadResult result = new ShipmentLoadResult();
            string path = Path.Combine(dataDirectory, ShipmentsFile);
            string shown = Path.Combine(DataFolder, ShipmentsFile);
            result.Messages.Add($"Чтение {shown}...");

            if (!Directory.Exists(dataDirectory))
            {
                result.HasFileError = true;
                result.Messages.Add($"Папка {DataFolder} не найдена (путь: {dataDirectory}).");
                return result;
            }

            if (!File.Exists(path))
            {
                result.HasFileError = true;
                result.Messages.Add($"Файл {shown} не найден.");
                return result;
            }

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

                        result.Read++;

                        try
                        {
                            int lineWarnings;
                            string warning;
                            Shipment shipment = ParseShipment(
                                line,
                                lineNumber,
                                tariffs,
                                surchargeOptions,
                                out lineWarnings,
                                out warning);

                            if (warning.Length > 0)
                            {
                                result.Messages.Add($"Предупреждение в строке {lineNumber}: {warning}");
                                LogError(ShipmentsFile, lineNumber, warning);
                            }

                            result.Warnings += lineWarnings;
                            result.Items.Add(shipment);
                        }
                        catch (FormatException ex)
                        {
                            result.Skipped++;
                            result.Messages.Add($"Ошибка в строке {lineNumber}: {ex.Message} Строка пропущена.");
                            LogError(ShipmentsFile, lineNumber, ex.Message);
                        }
                        catch (ArgumentException ex)
                        {
                            result.Skipped++;
                            result.Messages.Add($"Ошибка в строке {lineNumber}: {ex.Message} Строка пропущена.");
                            LogError(ShipmentsFile, lineNumber, ex.Message);
                        }
                        catch (IndexOutOfRangeException)
                        {
                            result.Skipped++;
                            string reason = "неверное число полей.";
                            result.Messages.Add($"Ошибка в строке {lineNumber}: {reason} Строка пропущена.");
                            LogError(ShipmentsFile, lineNumber, reason);
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                result.HasFileError = true;
                result.Messages.Add($"Файл {shown} не найден.");
                return result;
            }
            catch (DirectoryNotFoundException)
            {
                result.HasFileError = true;
                result.Messages.Add($"Папка {DataFolder} не найдена (путь: {dataDirectory}).");
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                result.HasFileError = true;
                result.Messages.Add($"Ошибка: нет прав на чтение файла {shown}.");
                return result;
            }
            catch (IOException)
            {
                result.HasFileError = true;
                result.Messages.Add($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
                return result;
            }

            return result;
        }

        public string SaveInvoice(IReadOnlyList<DeliveryCost> results, double total)
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            string fileName = $"invoice_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", Invariant)}.csv";
            string path = Path.Combine(reportsDirectory, fileName);
            string shown = Path.Combine(ReportsFolder, fileName);

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("Номер;Расчётный вес;Зона;Перевозка;Надбавки;Страхование;Итого");

            foreach (DeliveryCost result in results)
            {
                csv.AppendLine(
                    $"{result.Shipment.Number};{F(result.CalculatedWeight)};{result.Zone.Name};" +
                    $"{F(result.Transport)};{F(result.SurchargeTotal)};{F(result.Insurance)};{F(result.Total)}");
            }

            csv.AppendLine($";;;;;Итого по партии;{F(total)}");

            try
            {
                Directory.CreateDirectory(reportsDirectory);
                File.WriteAllText(path, csv.ToString(), new UTF8Encoding(true));
                return shown;
            }
            catch (UnauthorizedAccessException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
            catch (IOException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
        }

        public string SaveReport(string text)
        {
            string fileName = $"report_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", Invariant)}.txt";
            string path = Path.Combine(reportsDirectory, fileName);
            string shown = Path.Combine(ReportsFolder, fileName);

            try
            {
                Directory.CreateDirectory(reportsDirectory);

                using (StreamWriter writer = new StreamWriter(path, false, new UTF8Encoding(true)))
                {
                    writer.WriteLine("ОТЧЁТ О СТОИМОСТИ АВТОДОСТАВКИ ГРУЗА");
                    writer.WriteLine($"Дата формирования: {DateTime.Now.ToString("dd.MM.yyyy HH:mm", Invariant)}");
                    writer.WriteLine(new string('=', 60));
                    writer.Write(text);
                }

                return shown;
            }
            catch (DirectoryNotFoundException)
            {
                throw new DataAccessException($"Ошибка: папка {ReportsFolder} не найдена.");
            }
            catch (UnauthorizedAccessException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
            catch (IOException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
        }

        public string SaveHistory(IReadOnlyList<DeliveryCost> history)
        {
            if (history == null)
            {
                throw new ArgumentNullException(nameof(history));
            }

            string fileName = $"history_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm", Invariant)}.csv";
            string path = Path.Combine(reportsDirectory, fileName);
            string shown = Path.Combine(ReportsFolder, fileName);

            StringBuilder csv = new StringBuilder();
            csv.AppendLine("№;Дата;Описание;Итог");

            for (int i = 0; i < history.Count; i++)
            {
                DeliveryCost result = history[i];
                csv.AppendLine(
                    $"{i + 1};{result.CreatedAt.ToString("dd.MM.yyyy HH:mm", Invariant)};" +
                    $"{result};{F(result.Total)}");
            }

            try
            {
                Directory.CreateDirectory(reportsDirectory);
                File.WriteAllText(path, csv.ToString(), new UTF8Encoding(true));
                return shown;
            }
            catch (UnauthorizedAccessException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
            catch (IOException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
        }

        public void AppendJournal(string operation, int records, double total)
        {
            string path = Path.Combine(reportsDirectory, JournalFile);
            string shown = Path.Combine(ReportsFolder, JournalFile);

            try
            {
                Directory.CreateDirectory(reportsDirectory);
                bool needHeader = !File.Exists(path) || new FileInfo(path).Length == 0;

                using (StreamWriter writer = new StreamWriter(path, true, new UTF8Encoding(true)))
                {
                    if (needHeader)
                    {
                        writer.WriteLine("Дата;Операция;Записей;Итого");
                    }

                    writer.WriteLine(
                        $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Invariant)};{operation};{records};{F(total)}");
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
            catch (IOException)
            {
                throw new DataAccessException($"Ошибка: файл {shown} занят другой программой. Закройте его и повторите.");
            }
        }

        private Shipment ParseShipment(
            string line,
            int lineNumber,
            IReadOnlyDictionary<int, Tariff> tariffs,
            IReadOnlyList<ISurchargeOption> surchargeOptions,
            out int warnings,
            out string warning)
        {
            warnings = 0;
            warning = string.Empty;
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
                throw new FormatException($"поле «Хрупкий» \"{fields[5].Trim()}\" не является целым числом.");
            }

            if (fragileFlag != 0 && fragileFlag != 1)
            {
                throw new FormatException("поле «Хрупкий» должно содержать 0 или 1.");
            }

            double declaredValue = ParseDoubleField(fields[6], "объявленная стоимость");

            Tariff tariff;
            if (!tariffs.TryGetValue(tariffCode, out tariff))
            {
                warnings++;
                warning = $"неизвестный код тарифа \"{tariffCode}\", применён тариф «стандарт».";
                tariffs.TryGetValue(2, out tariff);
                if (tariff == null)
                {
                    tariff = new StandardTariff();
                }
            }

            Cargo cargo = new Cargo(weight, volume, fragileFlag == 1, declaredValue);
            Route route = new Route(distance);
            List<ISurcharge> surcharges = new List<ISurcharge>();

            foreach (ISurchargeOption option in surchargeOptions)
            {
                surcharges.Add(option.SelectForBatch(cargo));
            }

            return new Shipment(number, cargo, route, tariff, surcharges);
        }

        private static double ParseDoubleField(string text, string fieldName)
        {
            double value;
            if (!double.TryParse(text.Trim(), NumberStyles.Float, Invariant, out value))
            {
                throw new FormatException($"{fieldName} \"{text.Trim()}\" не является числом.");
            }

            return value;
        }

        private void LogError(string fileName, int lineNumber, string reason)
        {
            try
            {
                Directory.CreateDirectory(reportsDirectory);
                string record = lineNumber > 0
                    ? $"{fileName}, строка {lineNumber}: {reason}"
                    : $"{fileName}: {reason}";
                File.AppendAllText(
                    Path.Combine(reportsDirectory, ErrorsFile),
                    record + Environment.NewLine,
                    new UTF8Encoding(true));
            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (IOException)
            {
            }
        }

        private static string F(double value)
        {
            return value.ToString("F2", Invariant);
        }
    }
}
