using System;
using System.Globalization;

class GuessingGame
{
    public static double CheckNumber()
    {
        while (true)
        {
            string? input = Console.ReadLine();

            if (input == null)
            {
                return 0;
            }

            if (double.TryParse(input, out double number))
            {
                return number;
            }

            if (double.TryParse(input.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out number))
            {
                return number;
            }

            Console.Write("Значение должно быть числом: ");
        }
    }

    static double Calculations(double a, double b)
    {
        const double PI = Math.PI;
        double cos7 = Math.Pow(Math.Cos(PI), 7), ln05, sin2, res;

        a = a * PI / 180;
        ln05 = Math.Pow(Math.Log(Math.Pow(b, 4)), 0.5);
        sin2 = Math.Pow(Math.Sin(PI / 2 + a), 2);
        res = Math.Round((cos7 + ln05) / sin2, 2);

        return res;
    }

    void PlayRound(double res)
    {
        double answer = 0;
        int remainingAttempts = 3;
        bool checkAnswer = false;

        while (remainingAttempts != 0)
        {

            Console.Write("Введите результат: ");

            answer = Math.Round(CheckNumber(), 2);

            Console.WriteLine();
            if (res == answer)
            {
                Console.WriteLine("Ответ верный");
                remainingAttempts = 0;
                checkAnswer = true;
            }

            else
            {
                Console.WriteLine("Ответ неверный");
                remainingAttempts--;
                Console.WriteLine("Осталось попыток: " + remainingAttempts);
            }
        }

        if (!checkAnswer)
        {
            Console.WriteLine();
            Console.WriteLine("Вы проиграли :(");
            Console.Write("Верный ответ: ");
            Console.WriteLine(res.ToString());
        }
    }

    public void Run()
    {
        double a = 0, b = 1;

        Console.WriteLine();
        while (true)
        {
            Console.Write("Введите число a: ");
            a = CheckNumber();
            Console.Write("Введите число b: ");
            b = CheckNumber();

            double aRadians = a * Math.PI / 180;

            if (Math.Cos(aRadians) == 0)
            {
                Console.WriteLine("cos(a) не должен быть равен 0");
                continue;
            }

            if (Math.Abs(b) < 1)
            {
                Console.WriteLine("b должен быть <= -1 или >= 1");
                continue;
            }

            break;
        }

        double res = Calculations(a, b);

        PlayRound(res);
    }
}
