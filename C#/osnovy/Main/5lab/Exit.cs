using System;

class Exit
{
    public bool RequestExit()
    {
        char c;
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Вы уверены, что хотите выйти? (д/н)");
            string? input = Console.ReadLine();
            if (input == null)
            {
                return true;
            }

            bool t = char.TryParse(input, out c);
            if (t)
            {
                switch (c)
                {
                    case 'д':
                        return true;
                    case 'н':
                        return false;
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
}
