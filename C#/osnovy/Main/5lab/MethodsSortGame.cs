using System.Diagnostics;

class MethodsSortGame
{

    private int listSize;
    private int[] array;

    public MethodsSortGame(int lenList)
    {
        listSize = lenList;
        array = RandomArray(listSize);
    }

    public MethodsSortGame() : this(10)
    {
    }

    static int[] RandomArray(int n)
    {
        int[] a = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)

            a[i] = rnd.Next(-10, 10);
        return a;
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

    static void Swap(int[] a, int i, int j)
    {
        int tmp = a[i];
        a[i] = a[j];
        a[j] = tmp;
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

    public void SortGame()
    {
        int[] array2 = (int[])array.Clone();

        if (listSize <= 10)
        {
            Console.Write($"\nМасив до сортировки: ");
        }
        OutputArray(array);

        Stopwatch stopwatchGnome = Stopwatch.StartNew();
        GnomeSort(array);
        stopwatchGnome.Stop();
        long timeGnome = stopwatchGnome.ElapsedMilliseconds;

        Stopwatch stopwatchSelection = Stopwatch.StartNew();
        SelectionSort(array2);
        stopwatchSelection.Stop();
        long timeSelection = stopwatchSelection.ElapsedMilliseconds;

        if (listSize <= 10)
        {
            Console.Write("\nМасив после сортировки: ");
            OutputArray(array);
        }
        Console.WriteLine();
        OutputResult(timeSelection, timeGnome);
    }
}