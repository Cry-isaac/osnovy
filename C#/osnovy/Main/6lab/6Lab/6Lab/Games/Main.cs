using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq.Expressions;
using System.Diagnostics;
using System.Threading;
using System.Linq;
using System.Runtime.CompilerServices;

/// <summary>
/// Точка входа в программу и главное меню.
/// </summary>
class Program
{
    private static int listSize = 10;
    private static MethodsSortGame? sortGame;

    /// <summary>
    /// Запускает игру «Отгадай ответ».
    /// </summary>
    static void Game1()
    {
        MethodsGuessingGame.GuessingGame();
    }

    /// <summary>
    /// Выводит информацию об авторе.
    /// </summary>
    static void Game2()
    {
        Console.WriteLine();
        Console.WriteLine("Никаноров Артемий Сергеевич - 09.03.01 ИВТ");
    }

    /// <summary>
    /// Запускает игру «Сортировка массива» с размером, введённым пользователем.
    /// </summary>
    static void Game3()
    {
        listSize = Check.CheckListSize();
        sortGame = new MethodsSortGame(listSize);
        sortGame.SortGame();
    }

    /// <summary>
    /// Запускает игру «Змейка».
    /// </summary>
    static void Game4()
    {
        Game.SnakeGame();
    }

    /// <summary>
    /// Запрашивает у пользователя подтверждение выхода из программы.
    /// </summary>
    /// <returns><c>true</c>, если пользователь хочет продолжить работу; иначе <c>false</c>.</returns>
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

    /// <summary>
    /// Главный метод программы: отображает меню и обрабатывает выбор пользователя.
    /// </summary>
    static void Games()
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