using System;
using System.Globalization;

/// <summary>
/// Игра «Отгадай ответ»: программа вычисляет значение математического выражения,
/// а пользователь должен угадать результат за ограниченное число попыток.
/// </summary>
static class MethodsGuessingGame
{
    /// <summary>
    /// Проверяет корректность введённых параметров <paramref name="a"/> и <paramref name="b"/>.
    /// </summary>
    /// <param name="a">Угол в градусах; косинус угла не должен быть равен нулю.</param>
    /// <param name="b">Число, модуль которого должен быть не меньше 1.</param>
    /// <returns><c>true</c>, если параметры допустимы; иначе <c>false</c>.</returns>
    static bool CheckEnter(double a, double b)
    {
        double aRadians = a * Math.PI / 180;

        if (Math.Cos(aRadians) == 0)
        {
            Console.WriteLine("cos(a) не должен быть равен 0");
            return false;
        }

        if (Math.Abs(b) < 1)
        {
            Console.WriteLine("b должен быть <= -1 или >= 1");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Вычисляет значение выражения ((cos(π))^7 + √ln(b^4)) / sin^2(π/2 + a),
    /// где угол <paramref name="a"/> задаётся в градусах.
    /// </summary>
    /// <param name="a">Угол в градусах.</param>
    /// <param name="b">Число, для которого |b| ≥ 1.</param>
    /// <returns>Результат вычисления, округлённый до двух знаков после запятой.</returns>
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

    /// <summary>
    /// Запускает игру: запрашивает параметры <c>a</c> и <c>b</c>,
    /// вычисляет правильный ответ и даёт пользователю три попытки его угадать.
    /// </summary>
    public static void GuessingGame()
    {
        double a = 0, b = 1;

        while (true)
        {
            Console.Write("Введите число a: ");
            a = Check.CheckNumber();
            Console.Write("Введите число b: ");
            b = Check.CheckNumber();

            if (CheckEnter(a, b))
            {
                break;
            }
        }

        double res = Calculations(a, b);

        double answer = 0;
        int remainingAttempts = 3;
        bool checkAnswer = false;

        while (remainingAttempts != 0)
        {
            Console.Write("Введите результат: ");

            answer = Math.Round(Check.CheckNumber(), 2);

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
}
