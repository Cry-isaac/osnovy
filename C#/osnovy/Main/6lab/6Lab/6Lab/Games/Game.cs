/// <summary>
/// Игра «Змейка»: управление змейкой на поле 20×20 с препятствиями и едой.
/// </summary>
static class Game
{
    const int FRAME_DELAY_MS = 150;
    const int ROWS = 20;
    const int COLS = 20;
    const char EMPTY = '.';
    const char OBSTACLE = '#';
    const char SNAKE_HEAD = '$';
    const char SNAKE_BODY = '0';
    const char FOOD = '4';

    /// <summary>
    /// Выводит игровое поле в консоль: каждый символ поля печатается через пробел.
    /// </summary>
    /// <param name="field">Двумерное игровое поле, представленное массивом строк.</param>
    static void PrintField(char[][] field)
    {
        for (int i = 0; i < field.Length; i++)
        {
            for (int j = 0; j < field[i].Length; j++)
                Console.Write(field[i][j] + " ");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Создаёт случайный набор препятствий на поле заданного размера.
    /// </summary>
    /// <param name="rows">Количество строк поля.</param>
    /// <param name="cols">Количество столбцов поля.</param>
    /// <returns>Массив координат препятствий; каждая координата — пара [строка, столбец].</returns>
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

    /// <summary>
    /// Выбирает случайную свободную клетку поля, не занятую препятствием или змейкой.
    /// </summary>
    /// <param name="rows">Количество строк поля.</param>
    /// <param name="cols">Количество столбцов поля.</param>
    /// <param name="obstacles">Координаты препятствий на поле.</param>
    /// <param name="snake">Координаты клеток, занятых змейкой.</param>
    /// <param name="random">Генератор случайных чисел.</param>
    /// <returns>Координаты свободной клетки в виде пары [строка, столбец].</returns>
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

    /// <summary>
    /// Обрабатывает нажатия клавиш: меняет направление движения змейки,
    /// ставит игру на паузу или завершает её.
    /// </summary>
    /// <param name="directionRow">Изменение координаты строки за один шаг змейки.</param>
    /// <param name="directionCol">Изменение координаты столбца за один шаг змейки.</param>
    /// <param name="paused">Признак паузы; переключается клавишей P.</param>
    /// <param name="exit">Признак выхода из игры; устанавливается клавишей Esc.</param>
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

    /// <summary>
    /// Запускает игру «Змейка»: управление стрелками, P — пауза, Esc — выход.
    /// После проигрыша предлагает начать заново (R) или выйти (Esc).
    /// </summary>
    public static void SnakeGame()
    {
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
}