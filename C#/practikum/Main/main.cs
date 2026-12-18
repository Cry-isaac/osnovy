using System;
using System.Globalization;

class Program
{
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
            { 1, ("эконом", 0.8) },
            { 2, ("стандарт", 1.0) },
            { 3, ("экспресс", 1.5) }
        };

        Console.Write("Тариф (1 - эконом, 2 - стандарт, 3 - экспресс): ");

        byte choicePlayer = 2;

        while (!byte.TryParse(Console.ReadLine(), out choicePlayer))
        {
            Console.Write("Введите корректное значение!\nТариф (1 - эконом, 2 - стандарт, 3 - экспресс): ");
        }

        rate = RATES[choicePlayer].Coef;
        rateName = RATES[choicePlayer].Name;
        Console.WriteLine($"Выбран тариф «{rateName}», множитель {rate}.\n");
    }

    static void ConfigureAllowances(out bool fragile, out bool insurance, out double price)
    {
        const double PRICE_MIN = 0;
        const string PRICE = "Объявленная стоимость груза (руб.): ";
        const string ERROR_MIN = "Ошибка: {0} ниже предела, расчёт невозможен. Повторите ввод.";
        string priceError = string.Format(ERROR_MIN, "цена");

        fragile = CheckBool("Хрупкий груз? (д/н):");
        insurance = CheckBool("Страховать груз? (д/н):");

        price = CheckNumber(PRICE, "", ERROR_MIN, PRICE_MIN);
        Console.WriteLine("Надбавки сохранены.\n");

    }

    static void Calculation(string rateName, double rate, bool fragile, bool insurance, double price, double weight, double volume, double distance)
    {
        const double PAYMENT_FOR_DELIVERY = 1500.00, TRANSPORTATION_RATE = 0.12;

        const int COEF = 250, DISTANCE_CITY = 100, DISTANCE_REGIONAL = 1000, DISTANCE_MIN = 0;
        const byte SHIFT = 35;

        double deliveryFragile = 0, deliveryInsurance = 0;

        var RATES = new Dictionary<string, (double Coef, string Range)>
        {
            { "городская", (0.2, $"({DISTANCE_MIN}-{DISTANCE_CITY} км)")},
            { "региональная", (0.12, $"({DISTANCE_CITY}-{DISTANCE_REGIONAL} км)")},
            { "магистральная", (0.09, $"(>{DISTANCE_REGIONAL} км)")}
        };

        string z;

        CultureInfo ruCulture = new CultureInfo("ru-RU");

        if (distance < DISTANCE_CITY)
        {
            z = "городская";
        }
        else if (distance < DISTANCE_REGIONAL)
        {
            z = "региональная";
        }
        else
        {
            z = "магистральная";
        }

        double volumeWeight = (double)COEF * volume;
        double calculatedWeight = Math.Max(volumeWeight, weight);

        double paymentForTransportation = calculatedWeight * distance * TRANSPORTATION_RATE;

        double deliveryRate = paymentForTransportation * rate;

        if (fragile)
        {
            deliveryFragile = deliveryRate * 1.2;
        }

        if (insurance)
        {
            deliveryInsurance = price * 0.01;
        }

        double finalCost = deliveryFragile + deliveryInsurance + PAYMENT_FOR_DELIVERY;

        Console.WriteLine("\n--- Промежуточные расчёты ---");
        Console.WriteLine($"Объёмный вес {volumeWeight.ToString("N2", ruCulture),SHIFT + 16} кг");
        Console.WriteLine($"Расчётный вес (наибольший) {calculatedWeight.ToString("N2", ruCulture),SHIFT + 2} кг");
        Console.WriteLine($"Зона расстояния {z,SHIFT + 2}");
        Console.WriteLine($"Тариф зоны  {RATES[z].Coef.ToString("N2", ruCulture),SHIFT + 2} руб./(кг*км)");
        Console.WriteLine($"Плата за перевозку (базовая) {paymentForTransportation.ToString("N2", ruCulture),SHIFT} руб./(кг*км)");
        Console.WriteLine($"С учётом тарифа <{rateName}> {deliveryRate.ToString("N2", ruCulture),SHIFT} руб./(кг*км)");
        Console.WriteLine($"С учётом надбавки за хрупкость {deliveryFragile.ToString("N2", ruCulture),SHIFT} руб./(кг*км)");
        Console.WriteLine($"Страхование {deliveryInsurance.ToString("N2", ruCulture),SHIFT} руб.");

        Console.WriteLine("\n--- Результат --- ");
        Console.WriteLine($"Плата за подачу {PAYMENT_FOR_DELIVERY.ToString("N2", ruCulture),SHIFT} руб.");
        Console.WriteLine($"Итоговая стоимость доставки {finalCost.ToString("N2", ruCulture),SHIFT - 1} руб.");

        Console.WriteLine("\n--- Интерпретация ---");
        if (volumeWeight > weight)
        {
            Console.WriteLine("Оплата по объёмному весу (груз лёгкий, но объёмный).");
        }
        else
        {
            Console.WriteLine("Оплата по обычному весу");
        }

        Console.WriteLine($"Зона: {z} {RATES[z].Range}.");

        if (insurance && price < finalCost)
        {
            Console.WriteLine("Внимание: стоимость доставки превышает объявленную стоимость груза.");
        }

        Console.WriteLine("\n--- Расчёт завершён ---\n");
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
        Console.WriteLine("   1. Ввести параметры груза и маршрута");
        Console.WriteLine("   2. Выбрать тариф");
        Console.WriteLine("   3. Настроить надбавки");
        Console.WriteLine("   4. Рассчитать стоимость");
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
                case 0:
                    Console.WriteLine("Работа программы завершена.");
                    break;
            }
        } while (choisePlayer != 0);
    }


}
