using System.Diagnostics;

/// <summary>
/// Игра «Сортировка массива»: создаёт случайный массив заданного размера
/// и сравнивает время гномьей сортировки и сортировки выбором.
/// </summary>
class MethodsSortGame
{
    private int listSize;
    private int[] array;

    /// <summary>
    /// Создаёт экземпляр игры с массивом указанного размера.
    /// </summary>
    /// <param name="lenList">Размер создаваемого массива.</param>
    public MethodsSortGame(int lenList)
    {
        listSize = lenList;
        array = RandomArray(listSize);
    }

    /// <summary>
    /// Создаёт экземпляр игры с массивом размера по умолчанию (10 элементов).
    /// </summary>
    public MethodsSortGame() : this(10)
    {
    }

    /// <summary>
    /// Создаёт массив случайных целых чисел в диапазоне от -10 до 9.
    /// </summary>
    /// <param name="n">Количество элементов массива.</param>
    /// <returns>Массив из <paramref name="n"/> случайных чисел.</returns>
    static int[] RandomArray(int n)
    {
        int[] a = new int[n];
        Random rnd = new Random();

        for (int i = 0; i < n; i++)

            a[i] = rnd.Next(-10, 10);
        return a;
    }

    /// <summary>
    /// Выводит массив в консоль, если его длина не превышает 10 элементов;
    /// иначе выводит сообщение о невозможности вывода.
    /// </summary>
    /// <param name="a">Массив для вывода.</param>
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

    /// <summary>
    /// Меняет местами два элемента массива по указанным индексам.
    /// </summary>
    /// <param name="a">Массив, в котором выполняется обмен.</param>
    /// <param name="i">Индекс первого элемента.</param>
    /// <param name="j">Индекс второго элемента.</param>
    static void Swap(int[] a, int i, int j)
    {
        int tmp = a[i];
        a[i] = a[j];
        a[j] = tmp;
    }

    /// <summary>
    /// Сортирует массив по возрастанию методом сортировки выбором.
    /// </summary>
    /// <param name="a">Массив, который нужно отсортировать.</param>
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

    /// <summary>
    /// Сортирует массив по возрастанию гномьей сортировкой.
    /// </summary>
    /// <param name="a">Массив, который нужно отсортировать.</param>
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

    /// <summary>
    /// Выводит в консоль результаты сравнения времени работы двух сортировок.
    /// </summary>
    /// <param name="timeSelection">Время сортировки выбором в миллисекундах.</param>
    /// <param name="timeGnome">Время гномьей сортировки в миллисекундах.</param>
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

    /// <summary>
    /// Запускает игру: выводит исходный массив, сортирует две его копии
    /// гномьей сортировкой и сортировкой выбором, затем выводит результат и время.
    /// </summary>
    public void SortGame()
    {
        int[] array2 = (int[])array.Clone();

        if (listSize <= 10)
        {
            Console.Write($"\nМассив до сортировки: ");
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
            Console.Write("\nМассив после сортировки: ");
            OutputArray(array);
        }
        Console.WriteLine();
        OutputResult(timeSelection, timeGnome);
    }
}
