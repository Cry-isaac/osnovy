using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Diagnostics;
using System.Threading;
using System.Linq;
using System.Runtime.CompilerServices;

class Program
{
    private static int listSize = 10;
    private static MethodsSortGame? sortGame;

    static void Game1()
    {
        MethodsGuessingGame.GuessingGame();
    }

    static void Game2()
    {
        Console.WriteLine();
        Console.WriteLine("Никаноров Артемий Сергеевич - 09.03.01 ИВТ");
    }

    static void Game3()
    {
        listSize = Check.CheckListSize();
        sortGame = new MethodsSortGame(listSize);
        sortGame.SortGame();
    }

    static void Game4()
    {
        Game.SnakeGame();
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

            byte choicePlayer = (byte)Check.CheckNumber();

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