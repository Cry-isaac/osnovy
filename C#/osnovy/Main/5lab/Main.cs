using System;

class Program
{
    private static readonly GuessingGame guessingGame = new GuessingGame();
    private static readonly SortGame sortGame = new SortGame();
    private static readonly Info info = new Info();
    private static readonly SnakeGame snakeGame = new SnakeGame();
    private static readonly Exit exit = new Exit();

    static void Game1()
    {
        guessingGame.Run();
    }

    static void Game2()
    {
        info.Run();
    }

    static void Game3()
    {
        sortGame.Run();
    }

    static void Game4()
    {
        snakeGame.Run();
    }

    static bool Game5()
    {
        return !exit.RequestExit();
    }

    static int ReadMenuChoice()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null)
            {
                return 5;
            }

            if (int.TryParse(input, out int choice) && choice >= 1 && choice <= 5)
            {
                return choice;
            }

            Console.Write("Введите число от 1 до 5: ");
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

            int choicePlayer = ReadMenuChoice();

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
            }
        }
    }
}
