using System;
using System.Diagnostics;

class SortGame
{
    static int[] RandomArray(int n)
    {
        int[] a = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)

            a[i] = rnd.Next(-10, 10);
        return a;
    }

    static void Swap(int[] a, int i, int j)
    {
        int tmp = a[i];
        a[i] = a[j];
        a[j] = tmp;
    }

    static void OutputArray(int[] a)
    {
        if (a.Length <= 10)
        {
            foreach (int i in a)
                Console.Write("{0} ", i);
        }
        else
        {
            Console.WriteLine("\nМассивы не могут быть выведены на экран, так как длина массива больше 10");
        }
    }

    static void SelectionSort(int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < a.Length; j++)
            {
                if (a[j] < a[min])
                    min = j;
            }
            if (min != i)
                Swap(a, i, min);
        }
    }

    static void GnomeSort(int[] a)

    {
        int i = 0;
        while (i < a.Length)
        {
            if (i == 0 || a[i] >= a[i - 1])
            {
                i++;
            }
            else
            {
                Swap(a, i, i - 1);
                i--;
            }
        }
    }

    static void OutputResult(long timeSelection, long timeGnome)
    {
        Console.WriteLine($"\nВремя гномьей сортировки: {timeGnome} мс");
        Console.WriteLine($"Время сортировки выбором: {timeSelection} мс");
        if (timeGnome > timeSelection)
        {
            Console.WriteLine($"Время сортировки выбором меньше гномьей сортировки на {timeGnome - timeSelection} мс");
        }
        else if (timeGnome < timeSelection)
        {
            Console.WriteLine($"Время гномьей сортировки меньше сортировки выбором на {timeSelection - timeGnome} мс");
        }
        else
        {
            Console.WriteLine($"Время гномьей сортировки равно времени сортировки выбором: {timeGnome} мс");
        }
    }

    static int CheckListSize()
    {
        while (true)
        {
            Console.Write("Введите размер массива: ");
            double value = GuessingGame.CheckNumber();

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

    public void Run()
    {
        int listSize = CheckListSize();
        int[] array1 = RandomArray(listSize);
        int[] array2 = (int[])array1.Clone();

        if (listSize <= 10)
        {
            Console.Write($"\nМассив до сортировки: ");
        }
        OutputArray(array1);

        Stopwatch stopwatchGnome = Stopwatch.StartNew();
        GnomeSort(array1);
        stopwatchGnome.Stop();
        long timeGnome = stopwatchGnome.ElapsedMilliseconds;

        Stopwatch stopwatchSelection = Stopwatch.StartNew();
        SelectionSort(array2);
        stopwatchSelection.Stop();
        long timeSelection = stopwatchSelection.ElapsedMilliseconds;

        if (listSize <= 10)
        {
            Console.Write("\nМассив после сортировки: ");
            OutputArray(array1);
        }
        Console.WriteLine();
        OutputResult(timeSelection, timeGnome);
    }
}
