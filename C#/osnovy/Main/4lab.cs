using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Diagnostics;
using System.Threading;
using System.Linq;

class Program
{

    static double CheckNumber()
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

    static void GuessingGame(double res)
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

    static int CheckListSize()
    {
        bool notZero = false;
        int listSize = 0;
        while (!notZero)
        {
            Console.Write("Введите размер масива: ");
            listSize = (int)CheckNumber();
            if (listSize >= 0)
            {
                notZero = true;
            }
            else
            {
                Console.WriteLine("Длина не может быть меньше 0");
            }
        }
        return listSize;
    }

    static void Game1()
    {
        bool checkA = false, checkB = false;
        double a = 0, b = 1;

        Console.WriteLine();
        while (!checkA || !checkB)
        {
            Console.Write("Введите число a: ");
            a = CheckNumber();
            Console.Write("Введите число b: ");
            b = CheckNumber();

            if (Math.Cos(a) == 0 && checkA)
            {
                Console.WriteLine("cos(a) должен не быть равен 0");
            }
            else if (-1 < b && b < 1 && checkB)
            {
                Console.WriteLine("b должен не быть <= -1 или >= 1");
            }
            else
            {
                checkA = true;
                checkB = true;
            }
        }

        double res = Calculations(a, b);

        GuessingGame(res);
    }

    static void Game2()
    {
        Console.WriteLine();
        Console.WriteLine("Никаноров Артемий Сергеевич - 09.03.01 ИВТ");
    }

    static void Game3()
    {
        int listSize = CheckListSize();
        int[] array1 = RandomArray(listSize);
        int[] array2 = (int[])array1.Clone();

        if (listSize <= 10)
        {
            Console.Write($"\nМасив до сортировки: ");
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
            Console.Write("\nМасив после сортировки: ");
            OutputArray(array1);
        }
        Console.WriteLine();
        OutputResult(timeSelection, timeGnome);
    }


    static void PrintField(char[][] field)
    {
        for (int i = 0; i < field.Length; i++)
        {
            for (int j = 0; j < field[i].Length; j++)
                Console.Write(field[i][j] + " ");
            Console.WriteLine();
        }
    }

    static int[][] RandomObstacles(int rows, int cols)
    {
        Random random = new Random();
        int count = random.Next(1, rows * cols / 20);
        int[][] obstacles = new int[count][];

        for (int i = 0; i < count; i++)
        {
            int[] cell;
            do
            {
                cell = new int[] { random.Next(0, rows), random.Next(0, cols) };
            } while (obstacles.Take(i).Any(o => o[0] == cell[0] && o[1] == cell[1]));

            obstacles[i] = cell;
        }

        return obstacles;
    }

    static int[] RandomFreeCell(int rows, int cols, int[][] obstacles, List<int[]> snake, Random random)
    {
        int[] cell;
        do
        {
            cell = new int[] { random.Next(0, rows), random.Next(0, cols) };
        } while (obstacles.Any(o => o[0] == cell[0] && o[1] == cell[1]) ||
                 snake.Any(s => s[0] == cell[0] && s[1] == cell[1]));

        return cell;
    }

    static void Control(ref int directionRow, ref int directionCol, ref bool paused, ref bool exit)
    {
        bool directionChanged = false;

        while (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            int newRow = directionRow;
            int newCol = directionCol;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    newRow = -1;
                    newCol = 0;
                    break;
                case ConsoleKey.DownArrow:
                    newRow = 1;
                    newCol = 0;
                    break;
                case ConsoleKey.LeftArrow:
                    newRow = 0;
                    newCol = -1;
                    break;
                case ConsoleKey.RightArrow:
                    newRow = 0;
                    newCol = 1;
                    break;
                case ConsoleKey.P:
                    paused = !paused;
                    continue;
                case ConsoleKey.Escape:
                    exit = true;
                    continue;
                default:
                    continue;
            }

            if (directionChanged)
                continue;

            if (newRow == -directionRow && newCol == -directionCol)
                continue;

            directionRow = newRow;
            directionCol = newCol;
            directionChanged = true;
        }
    }

    static void Game4()
    {
        const int FRAME_DELAY_MS = 150;
        const int ROWS = 20;
        const int COLS = 20;
        const char EMPTY = '.';
        const char OBSTACLE = '#';
        const char SNAKE_HEAD = '$';
        const char SNAKE_BODY = '0';
        const char FOOD = '4';

        Random random = new Random();
        bool playAgain = true;

        Console.CursorVisible = false;
        Console.Clear();

        while (playAgain)
        {
            char[][] field = new char[ROWS][];
            for (int i = 0; i < ROWS; i++)
            {
                field[i] = new char[COLS];
                for (int j = 0; j < COLS; j++)
                    field[i][j] = EMPTY;
            }

            int[][] obstacles = RandomObstacles(ROWS, COLS);

            int[] start = RandomFreeCell(ROWS, COLS, obstacles, new List<int[]>(), random);
            List<int[]> snake = new List<int[]>();
            snake.Add(start);
            int[] food = RandomFreeCell(ROWS, COLS, obstacles, snake, random);

            int directionRow = 0;
            int directionCol = 0;
            int score = 0;
            bool paused = false;
            bool exit = false;
            bool gameOver = false;
            string reason = "";

            while (!gameOver && !exit)
            {
                if (Console.KeyAvailable)
                    Control(ref directionRow, ref directionCol, ref paused, ref exit);

                if (exit)
                    break;

                if (!paused && (directionRow != 0 || directionCol != 0))
                {
                    Console.Clear();
                    int[] newHead = new int[]
                    {
                        snake[0][0] + directionRow,
                        snake[0][1] + directionCol
                    };

                    if (newHead[0] < 0 || newHead[0] >= ROWS ||
                        newHead[1] < 0 || newHead[1] >= COLS)
                    {
                        gameOver = true;
                        reason = "Змейка врезалась в стену!";
                    }
                    else if (obstacles.Any(o => o[0] == newHead[0] && o[1] == newHead[1]))
                    {
                        gameOver = true;
                        reason = "Змейка врезалась в препятствие!";
                    }
                    else
                    {
                        bool eating = newHead[0] == food[0] && newHead[1] == food[1];
                        int bodyLength = eating ? snake.Count : snake.Count - 1;

                        for (int i = 0; i < bodyLength; i++)
                        {
                            if (snake[i][0] == newHead[0] && snake[i][1] == newHead[1])
                            {
                                gameOver = true;
                                reason = "Змейка врезалась в своё тело!";
                                break;
                            }
                        }

                        if (!gameOver)
                        {
                            snake.Insert(0, newHead);

                            if (eating)
                            {
                                score++;
                                food = RandomFreeCell(ROWS, COLS, obstacles, snake, random);
                            }
                            else
                            {
                                snake.RemoveAt(snake.Count - 1);
                            }
                        }
                    }
                }

                for (int i = 0; i < ROWS; i++)
                    for (int j = 0; j < COLS; j++)
                        field[i][j] = EMPTY;

                for (int i = 0; i < obstacles.Length; i++)
                    field[obstacles[i][0]][obstacles[i][1]] = OBSTACLE;

                for (int i = 0; i < snake.Count; i++)
                    field[snake[i][0]][snake[i][1]] = i == 0 ? SNAKE_HEAD : SNAKE_BODY;

                field[food[0]][food[1]] = FOOD;

                Console.SetCursorPosition(0, 0);
                PrintField(field);
                Console.WriteLine($"Счёт: {score}");
                if (paused)
                    Console.WriteLine("ПАУЗА (P - продолжить, Esc - выход)          ");
                else if (directionRow == 0 && directionCol == 0)
                    Console.WriteLine("Нажмите стрелку для старта          ");
                else
                    Console.WriteLine("Стрелки/WASD - движение, P - пауза, Esc - выход");

                Thread.Sleep(FRAME_DELAY_MS);
            }

            Console.CursorVisible = true;

            if (exit)
                break;

            Console.SetCursorPosition(0, ROWS + 2);
            Console.WriteLine(reason);
            Console.WriteLine($"Собрано еды: {score}");
            Console.WriteLine("R - начать заново, Esc - выйти");

            ConsoleKey choice;
            do
            {
                choice = Console.ReadKey(true).Key;
            } while (choice != ConsoleKey.R && choice != ConsoleKey.Escape);

            if (choice == ConsoleKey.Escape)
                playAgain = false;

            Console.Clear();
            Console.CursorVisible = false;
        }

        Console.CursorVisible = true;
        Console.Clear();
    }

    static bool Game5()
    {
        char c;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Вы уверены, что хотите выйти? (д/н)");
            bool t = char.TryParse(Console.ReadLine(), out c);
            if (t)
            {
                switch (c)
                {
                    case 'д':
                        return false;
                    case 'н':
                        return true;
                    default:
                        Console.WriteLine();
                        Console.WriteLine("Неправильный ввод!");
                        Console.WriteLine();
                        break;
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Неправильный ввод!");
                Console.WriteLine();
            }
        }
    }

    static void Main()
    {
        bool working = true;

        while (working)
        {
            Console.WriteLine();
            Console.WriteLine("========Меню========");
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Игра");
            Console.WriteLine("5. Выход");
            Console.Write("Выберите пункт меню: ");

            byte choicePlayer = (byte)CheckNumber();

            switch (choicePlayer)
            {
                case 1:
                    Game1();
                    break;

                case 2:
                    Game2();
                    break;

                case 3:
                    Game3();
                    break;

                case 4:
                    Game4();
                    break;

                case 5:
                    working = Game5();
                    break;

                default:
                    Console.WriteLine("Введите корректный номер!");
                    break;
            }
        }
    }
}