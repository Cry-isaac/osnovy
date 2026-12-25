using System;
using System.Globalization;
using _6Lab;

/// <summary>
/// Класс для вычисления значения функции и дополнительного контроля результата.
/// </summary>
public static class GuessingFunction
{
    /// <summary>
    /// Допустимое отклонение при проверке cos(a) на равенство нулю.
    /// </summary>
    public const double CosEpsilon = 1e-9;

    /// <summary>
    /// Вычисляет значение выражения ((cos(π))^7 + √ln(b^4)) / sin^2(π/2 + a),
    /// где угол <paramref name="a"/> задаётся в градусах.
    /// </summary>
    public static double Calculate(double a, double b)
    {
        const double PI = Math.PI;

        double cos7 = Math.Pow(Math.Cos(PI), 7);
        double aRadians = a * PI / 180.0;
        double root = Math.Sqrt(Math.Log(Math.Pow(b, 4)));
        double sinSquared = Math.Pow(Math.Sin(PI / 2.0 + aRadians), 2);
        double result = (cos7 + root) / sinSquared;

        return Math.Round(result, 2);
    }

    /// <summary>
    /// Независимый контрольный расчёт по эквивалентным формулам:
    /// cos(π) = -1, sin(π/2 + a) = cos(a), ln(b^4) = 4·ln|b|.
    /// </summary>
    public static double CalculateControl(double a, double b)
    {
        double aRadians = a * Math.PI / 180.0;

        double numerator = -1.0 + Math.Sqrt(4.0 * Math.Log(Math.Abs(b)));
        double denominator = Math.Pow(Math.Cos(aRadians), 2);
        double result = numerator / denominator;

        return Math.Round(result, 2);
    }

    /// <summary>
    /// Вычисляет результат и проверяет его независимым контрольным расчётом.
    /// </summary>
    /// <returns><c>true</c>, если параметры допустимы и оба расчёта совпали.</returns>
    public static bool TryCalculateVerified(
        double a,
        double b,
        out double result,
        out double controlResult,
        out string error)
    {
        result = 0;
        controlResult = 0;
        error = string.Empty;

        if (!GuessingInputValidator.ValidateAngle(a, out error) ||
            !GuessingInputValidator.ValidateB(b, out error))
        {
            return false;
        }

        result = Calculate(a, b);
        if (!double.IsFinite(result))
        {
            error = "Результат не определён: слишком большие введённые значения.";
            return false;
        }

        controlResult = CalculateControl(a, b);
        if (!double.IsFinite(controlResult))
        {
            error = "Контрольный расчёт не дал конечного результата.";
            return false;
        }

        if (Math.Abs(result - controlResult) > 1e-9)
        {
            error = "Контроль правильности результата не пройден: основной и независимый расчёты разошлись.";
            return false;
        }

        return true;
    }
}

/// <summary>
/// Класс проверки пользовательского ввода и сравнения ответа с правильным значением.
/// </summary>
public static class GuessingInputValidator
{
    public const int MinAttempts = 1;
    public const int MaxAttempts = 20;

    /// <summary>
    /// Разбирает число с поддержкой точки и запятой как десятичного разделителя.
    /// </summary>
    public static bool TryParseDouble(string? text, out double value, out string error)
    {
        value = 0;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(text))
        {
            error = "поле не должно быть пустым. Введите число.";
            return false;
        }

        const NumberStyles styles = NumberStyles.Float;
        string trimmed = text.Trim();

        if (double.TryParse(trimmed, styles, CultureInfo.CurrentCulture, out value) &&
            double.IsFinite(value))
        {
            return true;
        }

        if (double.TryParse(trimmed, styles, CultureInfo.InvariantCulture, out value) &&
            double.IsFinite(value))
        {
            return true;
        }

        // Если в системе десятичный разделитель — точка, всё равно принимаем запятую.
        if (trimmed.Count(c => c == ',') == 1 && !trimmed.Contains('.'))
        {
            string withDot = trimmed.Replace(',', '.');
            if (double.TryParse(withDot, styles, CultureInfo.InvariantCulture, out value) &&
                double.IsFinite(value))
            {
                return true;
            }
        }

        error = "введите корректное число (например, 30 или 1,5).";
        return false;
    }

    /// <summary>
    /// Проверяет допустимость угла a: cos(a) не должен быть равен нулю.
    /// </summary>
    public static bool ValidateAngle(double a, out string error)
    {
        error = string.Empty;

        if (!double.IsFinite(a))
        {
            error = "угол a должен быть конечным числом.";
            return false;
        }

        double cos = Math.Cos(a * Math.PI / 180.0);
        if (Math.Abs(cos) < GuessingFunction.CosEpsilon)
        {
            error = "cos(a) не должен быть равен нулю (a не может быть равен 90° + 180°·k).";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Проверяет допустимость числа b: модуль должен быть не меньше 1.
    /// </summary>
    public static bool ValidateB(double b, out string error)
    {
        error = string.Empty;

        if (!double.IsFinite(b))
        {
            error = "число b должно быть конечным числом.";
            return false;
        }

        if (Math.Abs(b) < 1.0)
        {
            error = "модуль числа b должен быть не меньше 1 (b ≤ -1 или b ≥ 1).";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Проверяет оба параметра функции.
    /// </summary>
    public static bool ValidateParameters(double a, double b, out string error)
    {
        if (!ValidateAngle(a, out error))
        {
            return false;
        }

        return ValidateB(b, out error);
    }

    /// <summary>
    /// Проверяет количество попыток.
    /// </summary>
    public static bool ValidateAttempts(int attempts, out string error)
    {
        error = string.Empty;

        if (attempts < MinAttempts || attempts > MaxAttempts)
        {
            error = $"количество попыток должно быть от {MinAttempts} до {MaxAttempts}.";
            return false;
        }

        return true;
    }

    /// <summary>
    /// Сравнивает ответ пользователя (с округлением до двух знаков) с правильным значением.
    /// </summary>
    public static bool IsAnswerCorrect(double expected, double userAnswer)
    {
        if (!double.IsFinite(expected) || !double.IsFinite(userAnswer))
        {
            return false;
        }

        double rounded = Math.Round(userAnswer, 2);
        return Math.Abs(rounded - expected) < 1e-9;
    }
}

/// <summary>
/// Класс расчёта времени: хранит длительность раунда, оставшееся время и прогресс.
/// </summary>
public sealed class GuessingTimer
{
    private readonly System.Diagnostics.Stopwatch _stopwatch = new();

    public GuessingTimer(double durationSeconds)
    {
        if (!double.IsFinite(durationSeconds) || durationSeconds <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationSeconds));
        }

        Duration = TimeSpan.FromSeconds(durationSeconds);
    }

    public TimeSpan Duration { get; }

    public bool IsRunning => _stopwatch.IsRunning;

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public TimeSpan Remaining
    {
        get
        {
            TimeSpan remaining = Duration - _stopwatch.Elapsed;
            return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
        }
    }

    /// <summary>
    /// Доля истёкшего времени от 0 до 1.
    /// </summary>
    public double Progress
    {
        get
        {
            double value = 1.0 - Remaining.TotalSeconds / Duration.TotalSeconds;
            return Math.Clamp(value, 0.0, 1.0);
        }
    }

    public bool IsExpired => _stopwatch.Elapsed >= Duration;

    public void Start()
    {
        _stopwatch.Start();
    }

    public void Stop()
    {
        _stopwatch.Stop();
    }

    public void Reset()
    {
        _stopwatch.Reset();
    }
}

/// <summary>
/// Игра «Отгадай ответ»: программа вычисляет значение математического выражения,
/// а пользователь должен угадать результат за ограниченное число попыток.
/// </summary>
static class MethodsGuessingGame
{
    private const int ConsoleAttempts = 3;

    /// <summary>
    /// Консольный вариант игры, использующий те же классы проверки и расчёта.
    /// </summary>
    public static void GuessingGame()
    {
        double a = ReadParameter(
            "Введите число a: ",
            GuessingInputValidator.ValidateAngle);
        double b = ReadParameter(
            "Введите число b: ",
            GuessingInputValidator.ValidateB);

        if (!GuessingFunction.TryCalculateVerified(a, b, out double res, out _, out string error))
        {
            Console.WriteLine(error);
            return;
        }

        int remainingAttempts = ConsoleAttempts;
        bool checkAnswer = false;

        while (remainingAttempts > 0)
        {
            Console.Write("Введите результат: ");
            string? text = Console.ReadLine();

            if (!GuessingInputValidator.TryParseDouble(text, out double answer, out string inputError))
            {
                Console.WriteLine(inputError);
                continue;
            }

            if (GuessingInputValidator.IsAnswerCorrect(res, answer))
            {
                Console.WriteLine("Ответ верный");
                checkAnswer = true;
                break;
            }

            remainingAttempts--;
            Console.WriteLine("Ответ неверный");
            Console.WriteLine("Осталось попыток: " + remainingAttempts);
        }

        if (!checkAnswer)
        {
            Console.WriteLine("Вы проиграли :(");
            Console.WriteLine("Верный ответ: " + res.ToString(CultureInfo.CurrentCulture));
        }
    }

    private delegate bool ParameterValidator(double value, out string error);

    private static double ReadParameter(string prompt, ParameterValidator validator)
    {
        while (true)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();

            if (!GuessingInputValidator.TryParseDouble(text, out double value, out string parseError))
            {
                Console.WriteLine(parseError);
                continue;
            }

            if (validator(value, out string validationError))
            {
                return value;
            }

            Console.WriteLine(validationError);
        }
    }
}
