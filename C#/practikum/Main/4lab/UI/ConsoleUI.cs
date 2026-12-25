using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DeliveryApp.Data;
using DeliveryApp.Models;
using DeliveryApp.Services;

namespace DeliveryApp.UI
{
    public sealed class ConsoleUI
    {
        private const int SHIFT = 35;
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private readonly IShipmentRepository repository;
        private readonly Dictionary<int, Tariff> tariffs;
        private readonly TariffConfig settings;
        private readonly TariffLoadResult initialTariffs;
        private readonly IReadOnlyList<ISurchargeOption> surchargeOptions;
        private readonly List<DeliveryCost> history = new List<DeliveryCost>();

        private List<ISurcharge> surcharges;
        private DeliveryCalculator calculator;
        private Tariff selectedTariff;
        private string lastReportText = string.Empty;

        private Cargo cargo = new Cargo();
        private Route route = new Route();
        private bool parametersEntered;

        public ConsoleUI(
            IShipmentRepository repository,
            Dictionary<int, Tariff> tariffs,
            TariffLoadResult initialTariffs,
            IReadOnlyList<ISurchargeOption> surchargeOptions)
        {
            this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
            this.tariffs = tariffs ?? throw new ArgumentNullException(nameof(tariffs));
            this.initialTariffs = initialTariffs ?? throw new ArgumentNullException(nameof(initialTariffs));
            this.surchargeOptions = surchargeOptions ?? throw new ArgumentNullException(nameof(surchargeOptions));
            settings = initialTariffs.Config;
            calculator = new DeliveryCalculator(settings);

            if (!this.tariffs.ContainsKey(2))
            {
                throw new ArgumentException("В словаре тарифов отсутствует стандартный тариф.", nameof(tariffs));
            }

            selectedTariff = this.tariffs[2];
            surcharges = new List<ISurcharge>();

            foreach (ISurchargeOption option in this.surchargeOptions)
            {
                surcharges.Add(option.Select(false));
            }
        }

        public void Run()
        {
            Console.WriteLine("=====================================================");
            Console.WriteLine("         РАСЧЁТ СТОИМОСТИ АВТОДОСТАВКИ ГРУЗА         ");
            Console.WriteLine("=====================================================");

            foreach (string message in initialTariffs.Messages)
            {
                Console.WriteLine(message);
            }

            ShowMenu();

            byte choice = 1;
            do
            {
                Console.Write("Выберете пункт меню: ");

                while (!byte.TryParse(Console.ReadLine(), out choice))
                {
                    Console.Write("Введите корректное значение!\nВыберете пункт меню: ");
                }

                switch (choice)
                {
                    case 1:
                        InputParameters();
                        break;
                    case 2:
                        SelectTariff();
                        break;
                    case 3:
                        ConfigureSurcharges();
                        break;
                    case 4:
                        CalculateManual();
                        break;
                    case 5:
                        LoadTariffsFromFile();
                        break;
                    case 6:
                        BatchFromFile();
                        break;
                    case 7:
                        SaveLastReport();
                        break;
                    case 8:
                        ShowHistory();
                        break;
                    case 9:
                        ExportHistory();
                        break;
                    case 10:
                        ClearHistory();
                        break;
                    case 0:
                        Console.WriteLine("Работа программы завершена.");
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет.");
                        break;
                }
            }
            while (choice != 0);
        }

        private static void ShowMenu()
        {
            Console.WriteLine("   1. Ввести параметры груза и маршрута");
            Console.WriteLine("   2. Выбрать тариф");
            Console.WriteLine("   3. Настроить надбавки");
            Console.WriteLine("   4. Рассчитать стоимость");
            Console.WriteLine("   5. Загрузить тарифную сетку из файла");
            Console.WriteLine("   6. Рассчитать партию грузов из файла");
            Console.WriteLine("   7. Сохранить последний расчёт в отчёт (.txt)");
            Console.WriteLine("   8. Показать историю расчётов и статистику");
            Console.WriteLine("   9. Экспорт истории в CSV");
            Console.WriteLine("  10. Очистить историю");
            Console.WriteLine("   0. Выход");
            Console.WriteLine("-----------------------------------------------------");
        }

        private void InputParameters()
        {
            Cargo enteredCargo = new Cargo();
            enteredCargo.Fragile = cargo.Fragile;
            enteredCargo.DeclaredValue = cargo.DeclaredValue;

            ReadValidated("Масса груза (кг): ", delegate(double value) { enteredCargo.Weight = value; });
            ReadValidated("Объём груза (м3): ", delegate(double value) { enteredCargo.Volume = value; });

            Route enteredRoute = new Route();
            ReadValidated("Расстояние перевозки (км): ", delegate(double value) { enteredRoute.Distance = value; });

            cargo = enteredCargo;
            route = enteredRoute;
            parametersEntered = true;

            Console.WriteLine("Данные сохранены.\n");
        }

        private void SelectTariff()
        {
            Console.WriteLine("Тарифы:");

            foreach (KeyValuePair<int, Tariff> pair in tariffs)
            {
                Console.WriteLine($"   {pair.Key} - {pair.Value.Name} (x{F(pair.Value.Multiplier)})");
            }

            Console.Write("Выберите тариф: ");
            int code;

            while (!int.TryParse(Console.ReadLine(), out code) || !tariffs.ContainsKey(code))
            {
                Console.Write("Введите корректное значение!\nВыберите тариф: ");
            }

            selectedTariff = tariffs[code];
            Console.WriteLine($"Выбран тариф «{selectedTariff.Name}», множитель {F(selectedTariff.Multiplier)}.\n");
        }

        private void ConfigureSurcharges()
        {
            List<ISurcharge> configured = new List<ISurcharge>();
            List<string> selected = new List<string>();

            foreach (ISurchargeOption option in surchargeOptions)
            {
                bool answer = CheckBool(option.Question);
                option.ApplySelection(cargo, answer);
                configured.Add(option.Select(answer));

                if (answer)
                {
                    selected.Add(option.Label);
                }
            }

            surcharges = configured;
            ReadValidated("Объявленная стоимость груза (руб.): ", delegate(double value) { cargo.DeclaredValue = value; });

            if (selected.Count == 0)
            {
                Console.WriteLine("Надбавки сохранены: без надбавок.\n");
            }
            else
            {
                Console.WriteLine($"Надбавки сохранены: {string.Join(", ", selected)}.\n");
            }
        }

        private void CalculateManual()
        {
            if (!parametersEntered)
            {
                Console.WriteLine("Сначала введите параметры груза и маршрута (пункт 1).");
                return;
            }

            try
            {
                Shipment shipment = new Shipment(0, cargo, route, selectedTariff, surcharges);
                DeliveryCost result = calculator.Calculate(shipment);

                StringBuilder report = new StringBuilder();
                void Say(string text = "")
                {
                    Console.WriteLine(text);
                    report.AppendLine(text);
                }

                Say();
                Say("--- Промежуточные расчёты ---");
                Say($"Объёмный вес{F(result.VolumeWeight),SHIFT} кг");
                Say($"Расчётный вес (наибольший){F(result.CalculatedWeight),SHIFT} кг");
                Say($"Зона расстояния {result.Zone.Name} {result.Zone.Range}");
                Say($"Тариф зоны{F(result.Zone.Rate),SHIFT} руб./(кг*км)");
                Say($"Плата за перевозку (базовая){F(result.BaseTransport),SHIFT} руб.");
                Say($"С учётом тарифа «{selectedTariff.Name}»{F(result.Transport),SHIFT} руб.");
                Say($"Надбавки{F(result.SurchargeTotal),SHIFT} руб.");
                Say($"Страхование{F(result.Insurance),SHIFT} руб.");

                Say();
                Say("--- Результат ---");
                Say($"Плата за подачу{F(settings.BaseFee),SHIFT} руб.");
                Say($"Итоговая стоимость доставки{F(result.Total),SHIFT} руб.");

                Say();
                Say("--- Интерпретация ---");
                if (result.VolumeWeight > cargo.Weight)
                {
                    Say("Оплата по объёмному весу (груз лёгкий, но объёмный).");
                }
                else
                {
                    Say("Оплата по обычному весу.");
                }

                Say($"Зона: {result.Zone.Name} {result.Zone.Range}.");

                if (result.Insurance > 0 && cargo.DeclaredValue < result.Total)
                {
                    Say("Внимание: стоимость доставки превышает объявленную стоимость груза.");
                }

                Say();
                Say("--- Расчёт завершён ---");
                Say();

                lastReportText = report.ToString();
                history.Add(result);

                try
                {
                    repository.AppendJournal("Ручной расчёт", 1, result.Total);
                }
                catch (DataAccessException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static double ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                double number;

                if (double.TryParse(Console.ReadLine(), out number))
                {
                    return number;
                }

                Console.WriteLine("Ошибка: неверный ввод! Необходимо число!");
            }
        }

        private static void ReadValidated(string prompt, Action<double> assign)
        {
            while (true)
            {
                double value = ReadNumber(prompt);

                try
                {
                    assign(value);
                    return;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static bool CheckBool(string prompt)
        {
            char answer;
            Console.Write(prompt);

            while (!char.TryParse(Console.ReadLine(), out answer) || (answer != 'д' && answer != 'н'))
            {
                Console.WriteLine("\nОшибка: Введите д/н\n");
                Console.Write(prompt);
            }

            return answer == 'д';
        }

        private void LoadTariffsFromFile()
        {
            TariffLoadResult result = repository.LoadTariffs();

            foreach (string message in result.Messages)
            {
                Console.WriteLine(message);
            }

            settings.CopyFrom(result.Config);
            calculator = new DeliveryCalculator(settings);
            Console.WriteLine("Тарифная сетка обновлена.\n");
        }

        private void BatchFromFile()
        {
            ShipmentLoadResult loadResult = repository.LoadShipments(tariffs, surchargeOptions);

            foreach (string message in loadResult.Messages)
            {
                Console.WriteLine(message);
            }

            if (loadResult.HasFileError)
            {
                return;
            }

            Console.WriteLine(loadResult.Summary);

            if (loadResult.Items.Count == 0)
            {
                Console.WriteLine("Нет записей для расчёта.");
                return;
            }

            List<DeliveryCost> results = new List<DeliveryCost>();
            double batchTotal = 0;

            foreach (Shipment shipment in loadResult.Items)
            {
                DeliveryCost result = calculator.Calculate(shipment);
                results.Add(result);
                batchTotal += result.Total;
            }

            StringBuilder report = new StringBuilder();

            Console.WriteLine();
            Console.WriteLine("--- Расчёт партии ---");
            report.AppendLine("--- Расчёт партии ---");

            string header = string.Format(
                "{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
                "№", "Расч. вес", "Зона", "Перевозка", "Надбавки", "Страх.", "Итого");

            Console.WriteLine(header);
            report.AppendLine(header);

            foreach (DeliveryCost result in results)
            {
                string row = string.Format(
                    "{0,-4}{1,12}  {2,-15}{3,12}{4,11}{5,10}{6,16}",
                    result.Shipment.Number,
                    F(result.CalculatedWeight) + " кг",
                    result.Zone.Name,
                    F(result.Transport),
                    F(result.SurchargeTotal),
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

            List<int> volumePaid = new List<int>();
            foreach (DeliveryCost result in results)
            {
                if (result.VolumeWeight > result.Shipment.Cargo.Weight)
                {
                    volumePaid.Add(result.Shipment.Number);
                }
            }

            string interpretation = volumePaid.Count > 0
                ? $"По объёмному весу оплачиваются грузы: {string.Join(", ", volumePaid)}."
                : "Грузов, оплачиваемых по объёмному весу, нет.";

            Console.WriteLine(interpretation);
            report.AppendLine(interpretation);

            report.AppendLine();
            report.AppendLine("--- Детализация по грузам ---");

            foreach (DeliveryCost result in results)
            {
                report.AppendLine(
                    $"Груз {result.Shipment.Number}: масса {F(result.Shipment.Cargo.Weight)} кг, " +
                    $"объём {F(result.Shipment.Cargo.Volume)} м3, " +
                    $"объёмный вес {F(result.VolumeWeight)} кг, " +
                    $"расчётный вес {F(result.CalculatedWeight)} кг, " +
                    $"расстояние {F(result.Shipment.Route.Distance)} км, " +
                    $"зона {result.Zone.Name} {result.Zone.Range}, " +
                    $"тариф «{result.Shipment.Tariff.Name}» x{F(result.Shipment.Tariff.Multiplier)}, " +
                    $"перевозка {F(result.Transport)} руб., " +
                    $"надбавки {F(result.SurchargeTotal)} руб., " +
                    $"страхование {F(result.Insurance)} руб., итого {F(result.Total)} руб.");
            }

            lastReportText = report.ToString();
            history.AddRange(results);

            try
            {
                string invoicePath = repository.SaveInvoice(results, batchTotal);
                Console.WriteLine($"Отчёт сохранён: {invoicePath}");
                repository.AppendJournal("Партия грузов", results.Count, batchTotal);
            }
            catch (DataAccessException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("--- Расчёт завершён ---");
            Console.WriteLine();
        }

        private void SaveLastReport()
        {
            if (lastReportText.Length == 0)
            {
                Console.WriteLine("Нет расчётов для сохранения. Сначала выполните пункт 4 или 6.");
                return;
            }

            try
            {
                string path = repository.SaveReport(lastReportText);
                Console.WriteLine($"Отчёт сохранён: {path}");
            }
            catch (DataAccessException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowHistory()
        {
            Console.WriteLine();
            Console.WriteLine($"--- История расчётов ({history.Count}) ---");

            string header = string.Format(
                "{0,-4}{1,-18}{2,-40}{3,12}",
                "№", "Дата/время", "Описание", "Результат");

            Console.WriteLine(header);

            for (int i = 0; i < history.Count; i++)
            {
                DeliveryCost result = history[i];
                Console.WriteLine(string.Format(
                    "{0,-4}{1,-18}{2,-40}{3,12}",
                    i + 1,
                    result.CreatedAt.ToString("dd.MM.yyyy HH:mm", Invariant),
                    result.ToString(),
                    F(result.Total) + " руб."));
            }

            double minimum = 0;
            double maximum = 0;
            double sum = 0;

            if (history.Count > 0)
            {
                minimum = history[0].Total;
                maximum = history[0].Total;

                foreach (DeliveryCost result in history)
                {
                    minimum = Math.Min(minimum, result.Total);
                    maximum = Math.Max(maximum, result.Total);
                    sum += result.Total;
                }
            }

            double average = history.Count > 0 ? sum / history.Count : 0;

            Console.WriteLine(
                $"Статистика: записей {history.Count}, " +
                $"минимум {F(minimum)}, максимум {F(maximum)}, среднее {F(average)}");
            Console.WriteLine();
        }

        private void ExportHistory()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("История пуста.");
                return;
            }

            try
            {
                string path = repository.SaveHistory(history);
                Console.WriteLine($"Отчёт сохранён: {path}");
            }
            catch (DataAccessException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ClearHistory()
        {
            history.Clear();
            Console.WriteLine("История очищена.");
        }

        private static string F(double value)
        {
            return value.ToString("F2", Invariant);
        }
    }
}
