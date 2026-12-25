/// <summary>
/// Вспомогательные методы для чтения и проверки пользовательского ввода с консоли.
/// </summary>
static class Check
{
    /// <summary>
    /// Считывает с консоли число типа <see cref="double"/>.
    /// Повторяет запрос, пока пользователь не введёт корректное число.
    /// </summary>
    /// <returns>Введённое пользователем число.</returns>
    public static double CheckNumber()
    {
        bool isNumber = false;
        double number = 0;
        while (!isNumber)
        {
            isNumber = double.TryParse(Console.ReadLine(), out number);
            if (!isNumber)
            {
                Console.Write("Значение должно быть числом: ");
            }
        }
        return number;
    }

    /// <summary>
    /// Запрашивает у пользователя размер массива и проверяет,
    /// что значение находится в допустимом диапазоне.
    /// </summary>
    /// <returns>Размер массива — целое число от 0 до 1 000 000.</returns>
    public static int CheckListSize()
    {
        while (true)
        {
            Console.Write("Введите размер массива: ");
            double value = CheckNumber();

            if (value < 0)
            {
                Console.WriteLine("Длина не может быть меньше 0");
                continue;
            }

            if (value > 1_000_000)
            {
                Console.WriteLine("Слишком большой размер массива");
                continue;
            }

            return (int)value;
        }
    }
}
