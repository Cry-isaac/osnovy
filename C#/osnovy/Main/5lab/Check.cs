static class Check
{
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